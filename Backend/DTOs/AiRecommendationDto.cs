using System.Text.Json.Serialization;

namespace Backend.DTOs
{
    public class AiRecommendationDto
    {
        [JsonPropertyName("movieId")]
        public int MovieId { get; set; }
    }
}