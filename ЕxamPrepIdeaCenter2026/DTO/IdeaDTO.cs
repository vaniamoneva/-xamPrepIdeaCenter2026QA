using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace ЕxamPrepIdeaCenter2026.DTO
{
    internal class IdeaDTO
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
