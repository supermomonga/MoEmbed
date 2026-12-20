using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MoEmbed.Models.FxTwitter
{
    /// <summary>
    /// Represents media attached to a post.
    /// </summary>
    public class FxTwitterMediaContainer
    {
        /// <summary>
        /// Gets or sets all media attached to the post.
        /// </summary>
        [JsonPropertyName("all")]
        public List<FxTwitterMediaItem> All { get; set; }
    }
}
