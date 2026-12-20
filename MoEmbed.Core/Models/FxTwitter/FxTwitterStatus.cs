using System.Text.Json.Serialization;

namespace MoEmbed.Models.FxTwitter
{
    /// <summary>
    /// Represents a post returned by the FxTwitter API.
    /// </summary>
    public class FxTwitterStatus
    {
        /// <summary>
        /// Gets or sets the type of the status.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the status id.
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the URL of the post.
        /// </summary>
        [JsonPropertyName("url")]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the text of the post.
        /// </summary>
        [JsonPropertyName("text")]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the raw text and its entities.
        /// </summary>
        [JsonPropertyName("raw_text")]
        public FxTwitterRawText RawText { get; set; }

        /// <summary>
        /// Gets or sets the author of the post.
        /// </summary>
        [JsonPropertyName("author")]
        public FxTwitterAuthor Author { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the post is possibly sensitive.
        /// </summary>
        [JsonPropertyName("possibly_sensitive")]
        public bool PossiblySensitive { get; set; }

        /// <summary>
        /// Gets or sets the media attached to the post.
        /// </summary>
        [JsonPropertyName("media")]
        public FxTwitterMediaContainer Media { get; set; }

        /// <summary>
        /// Gets or sets the message of a tombstone status.
        /// </summary>
        [JsonPropertyName("message")]
        public string Message { get; set; }
    }
}
