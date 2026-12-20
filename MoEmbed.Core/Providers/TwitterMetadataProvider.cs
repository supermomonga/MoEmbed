using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using MoEmbed.Models;
using MoEmbed.Models.Metadata;

namespace MoEmbed.Providers
{
    /// <summary>
    /// Provides a Twitter/X specific metadata for the specified consumer request.
    /// </summary>
    public sealed class TwitterMetadataProvider : IMetadataProvider
    {
        private const string GROUP_STATUS_ID = "statusId";
        private static readonly Regex uriPattern = new(
            @$"^https://(?:[^/]+\.)?(?:twitter|x)\.com/(?:.*/)?status/(?<{GROUP_STATUS_ID}>\d+)",
            RegexOptions.IgnoreCase);

        bool IMetadataProvider.SupportsAnyHost
            => false;

        bool IMetadataProvider.IsEnabled
            => true;

        /// <inheritdoc/>
        public bool CanHandle(ConsumerRequest request)
            => request != null && CanHandle(request.Url);

        /// <summary>
        /// Determines whether this provider can handle the specified URL.
        /// </summary>
        /// <param name="uri">The URL to handle.</param>
        /// <returns>
        /// <c>true</c> if this provider can handle <paramref name="uri" />; otherwise <c>false</c>.
        /// </returns>
        public bool CanHandle(Uri uri)
            => uri != null && uriPattern.IsMatch(uri.ToString());

        /// <inheritdoc/>
        public Metadata GetMetadata(ConsumerRequest request)
        {
            var m = uriPattern.Match(request.Url.ToString());
            if (!m.Success)
            {
                return null;
            }
            return new TwitterMetadata
            {
                Url = request.Url.ToString(),
                StatusId = m.Groups[GROUP_STATUS_ID].Value,
            };
        }

        /// <inheritdoc/>
        public IEnumerable<string> GetSupportedHostNames()
        {
            yield return "twitter.com";
            yield return "x.com";
        }
    }
}
