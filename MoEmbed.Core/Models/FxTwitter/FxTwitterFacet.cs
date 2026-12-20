using System.Text.Json.Serialization;

namespace MoEmbed.Models.FxTwitter
{
    /// <summary>
    /// Represents an entity in raw text.
    /// </summary>
    public class FxTwitterFacet
    {
        /// <summary>
        /// Gets or sets the type of the entity.
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the id of the entity.
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the replacement URL of the entity.
        /// </summary>
        [JsonPropertyName("replacement")]
        public string Replacement { get; set; }
    }
}
