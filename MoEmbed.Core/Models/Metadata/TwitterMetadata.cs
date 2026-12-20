using MoEmbed.Models.FxTwitter;

using Portable.Xaml.Markup;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace MoEmbed.Models.Metadata
{
    /// <summary>
    /// Represents the <see cref="Metadata" /> for the URL of Twitter or X.
    /// </summary>
    [Serializable]
    [ContentProperty(nameof(Data))]
    public class TwitterMetadata : Metadata
    {
        /// <summary>
        /// Gets or sets the resolved data.
        /// </summary>
        [DefaultValue(null)]
        public EmbedData Data { get; set; }

        /// <summary>
        /// Gets or sets the requested URL.
        /// </summary>
        [DefaultValue(null)]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the Twitter status id.
        /// </summary>
        [DefaultValue(null)]
        public string StatusId { get; set; }

        [NonSerialized]
        private Task<EmbedData> _FetchTask;

        /// <summary>
        /// A <see cref="DateTime"/>that an exception was thrown in <see cref="_FetchTask"/>.
        /// </summary>
        [NonSerialized]
        private DateTime _LastFaulted;

        /// <inheritdoc />
        public override Task<EmbedData> FetchAsync(RequestContext context)
        {
            lock (this)
            {
                if (_FetchTask?.Status == TaskStatus.Faulted
                    && DateTime.Now > _LastFaulted + context.Service.ErrorResponseCacheAge)
                {
                    _FetchTask = null;
                }

                if (_FetchTask == null)
                {
                    if (Data != null)
                    {
                        _FetchTask = Task.FromResult(Data);
                    }
                    else
                    {
                        _FetchTask = FetchAsyncCore(context);
                        _FetchTask.ConfigureAwait(false);
                    }
                }
                return _FetchTask;
            }
        }

        private Task<EmbedData> FetchAsyncCore(RequestContext context)
            => context.ExecuteAsync(FetchOnceAsync).ContinueWith(t =>
            {
                _LastFaulted = t.IsFaulted ? DateTime.Now : default(DateTime);
                return t.Result;
            });

        /// <summary>
        /// Asynchronously returns embed data fetched from remote service without retries.
        /// </summary>
        /// <param name="context">The context of the request.</param>
        /// <returns>A task that represents the asynchronous fetch operation.</returns>
        private async Task<EmbedData> FetchOnceAsync(RequestContext context)
        {
            if (string.IsNullOrEmpty(StatusId)) return null;

            var req = new HttpRequestMessage(HttpMethod.Get, $"https://api.fxtwitter.com/2/status/{StatusId}");
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var res = await context.Service.HttpClient.SendAsync(req).ConfigureAwait(false);

            if (res.StatusCode == HttpStatusCode.BadRequest
                || res.StatusCode == HttpStatusCode.Unauthorized
                || res.StatusCode == HttpStatusCode.NotFound)
            {
                return Data = CreateNotFoundData();
            }

            res.EnsureSuccessStatusCode();

            FxTwitterResponse response;
            using (var stream = await res.Content.ReadAsStreamAsync().ConfigureAwait(false))
            {
                response = await JsonSerializer.DeserializeAsync<FxTwitterResponse>(stream).ConfigureAwait(false);
            }

            var status = response?.Status;
            if (status == null)
            {
                return Data = CreateNotFoundData();
            }

            if (status.Type == "tombstone")
            {
                return Data = new EmbedData()
                {
                    Url = Url,
                    Title = "Twitter",
                    Description = status.Message ?? status.Text,
                };
            }

            var author = status.Author;
            var policy = status.PossiblySensitive ? RestrictionPolicies.Restricted : RestrictionPolicies.Safe;

            var mediaLocations = new Dictionary<string, string>();
            if (status.RawText?.Facets != null)
            {
                foreach (var facet in status.RawText.Facets)
                {
                    if (facet.Type == "media" && !string.IsNullOrEmpty(facet.Id) && !string.IsNullOrEmpty(facet.Replacement))
                    {
                        mediaLocations[facet.Id] = facet.Replacement;
                    }
                }
            }

            var medias = new List<Media>();
            if (status.Media?.All != null)
            {
                foreach (var m in status.Media.All)
                {
                    medias.Add(ToMedia(m, status.Url, policy, mediaLocations));
                }
            }

            return Data = new EmbedData()
            {
                Url = Url,
                Title = author == null ? null : $"{author.Name} (@{author.ScreenName})",
                Description = status.Text,
                AuthorName = author?.Name,
                AuthorUrl = author?.Url,
                MetadataImage = author == null ? null : new Media()
                {
                    Type = MediaTypes.Image,
                    Thumbnail = new ImageInfo()
                    {
                        Url = author.AvatarUrl,
                        Height = 48,
                        Width = 48,
                    },
                    RawUrl = author.AvatarUrl,
                    Location = Url,
                    RestrictionPolicy = RestrictionPolicies.Safe
                },
                Medias = medias,
                RestrictionPolicy = policy,
                ProviderName = "Twitter",
                ProviderUrl = "https://twitter.com/",
            };
        }

        private EmbedData CreateNotFoundData() => new EmbedData()
        {
            Url = Url,
            Title = "Not found",
            Description = "Sorry, we can't create an embed for that. It may have been deleted or made private. Please try again.",
        };

        private static Media ToMedia(FxTwitterMediaItem m, string statusUrl, RestrictionPolicies policy, Dictionary<string, string> mediaLocations)
        {
            var type = m.Type switch
            {
                "photo" or "mosaic_photo" => MediaTypes.Image,
                "video" or "gif" => MediaTypes.Video,
                _ => MediaTypes.Image,
            };
            var rawUrl = type == MediaTypes.Video ? ToFxTwitterVideoUrl(m.Url) : m.Url;

            return new Media()
            {
                Type = type,
                Thumbnail = new ImageInfo()
                {
                    Url = m.ThumbnailUrl ?? m.Url,
                    Width = m.Width,
                    Height = m.Height,
                },
                RawUrl = rawUrl,
                Location = m.Id != null && mediaLocations.TryGetValue(m.Id, out var location) && !string.IsNullOrEmpty(location)
                    ? location
                    : statusUrl,
                RestrictionPolicy = policy,
            };
        }

        /// <summary>
        /// Rewrites a <c>video.twimg.com</c> URL to the FxTwitter video proxy URL.
        /// </summary>
        /// <remarks>
        /// <c>video.twimg.com</c> rejects requests whose <c>Referer</c> is not a Twitter/X
        /// domain with 403, which happens when consumers embed the URL in a browser page.
        /// The FxTwitter media host serves the same video without that restriction.
        /// </remarks>
        internal static string ToFxTwitterVideoUrl(string url)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            {
                return url;
            }

            if (!string.Equals(uri.Host, "video.twimg.com", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(uri.Host, "video-s.twimg.com", StringComparison.OrdinalIgnoreCase))
            {
                return url;
            }

            return "https://video.fxtwitter.com" + uri.PathAndQuery;
        }
    }
}
