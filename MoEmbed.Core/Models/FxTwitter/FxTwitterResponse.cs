using System.Text.Json.Serialization;

namespace MoEmbed.Models.FxTwitter
{
    /// <summary>
    /// Represents a response from the FxTwitter API.
    /// </summary>
    public class FxTwitterResponse
    {
        /// <summary>
        /// Gets or sets the HTTP-style status code.
        /// </summary>
        [JsonPropertyName("code")]
        public int Code { get; set; }

        /// <summary>
        /// Gets or sets the requested post.
        /// </summary>
        [JsonPropertyName("status")]
        public FxTwitterStatus Status { get; set; }
    }
}
