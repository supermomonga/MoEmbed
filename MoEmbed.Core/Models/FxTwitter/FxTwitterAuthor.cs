using System.Text.Json.Serialization;

namespace MoEmbed.Models.FxTwitter
{
    /// <summary>
    /// Represents the author of a post.
    /// </summary>
    public class FxTwitterAuthor
    {
        /// <summary>
        /// Gets or sets the display name of the author.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the screen name of the author.
        /// </summary>
        [JsonPropertyName("screen_name")]
        public string ScreenName { get; set; }

        /// <summary>
        /// Gets or sets the avatar URL of the author.
        /// </summary>
        [JsonPropertyName("avatar_url")]
        public string AvatarUrl { get; set; }

        /// <summary>
        /// Gets or sets the profile URL of the author.
        /// </summary>
        [JsonPropertyName("url")]
        public string Url { get; set; }
    }
}
