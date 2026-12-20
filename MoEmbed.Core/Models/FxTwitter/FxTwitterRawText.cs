using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MoEmbed.Models.FxTwitter
{
    /// <summary>
    /// Represents raw text and its entities.
    /// </summary>
    public class FxTwitterRawText
    {
        /// <summary>
        /// Gets or sets the raw text.
        /// </summary>
        [JsonPropertyName("text")]
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the entities in the raw text.
        /// </summary>
        [JsonPropertyName("facets")]
        public List<FxTwitterFacet> Facets { get; set; }
    }
}
