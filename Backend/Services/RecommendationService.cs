using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Backend.Services
{
    // Python API'sinden gelen JSON yanıtını karşılamak için bir DTO (Data Transfer Object)
    public class MovieIdDto
    {
        public int MovieId { get; set; }
    }

    public class RecommendationService : IRecommendationService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<RecommendationService> _logger;
        private readonly string _aiEngineBaseUrl;

        public RecommendationService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<RecommendationService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;

            // Yapay zeka motorunun adresini appsettings.json dosyasından al
            _aiEngineBaseUrl = _configuration["AiEngine:BaseUrl"];

            // GÜNCELLEME: Yapılandırmanın eksik olup olmadığını kontrol et
            if (string.IsNullOrEmpty(_aiEngineBaseUrl))
            {
                var errorMessage = "Yapay zeka motorunun adresi 'AiEngine:BaseUrl' appsettings.json dosyasında bulunamadı veya boş.";
                _logger.LogCritical(errorMessage);
                // Uygulamanın hatalı bir yapılandırmayla çalışmasını engellemek için bir istisna fırlat.
                throw new InvalidOperationException(errorMessage);
            }
        }

        public async Task<IEnumerable<int>> GetRecommendationIdsForUserAsync(int userId)
        {
            var client = _httpClientFactory.CreateClient();
            var requestUrl = $"{_aiEngineBaseUrl}/recommendations/{userId}";

            _logger.LogInformation("Yapay zeka motorundan öneri isteniyor. Kullanıcı: {UserId}, Adres: {Url}", userId, requestUrl);

            try
            {
                var response = await client.GetAsync(requestUrl);
                var content = await response.Content.ReadAsStringAsync();

                _logger.LogDebug("AI Engine yanıtı - Status: {StatusCode}, Content: {Content}", 
                    response.StatusCode, content.Length > 500 ? content.Substring(0, 500) + "..." : content);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Yapay zeka motoru bir hata döndürdü. Durum: {StatusCode}, İçerik: {Content}, Kullanıcı: {UserId}", 
                        response.StatusCode, content, userId);
                    return null;
                }

                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                };

                var movieDtos = JsonSerializer.Deserialize<List<MovieIdDto>>(content, options);

                if (movieDtos == null)
                {
                    _logger.LogError("Yapay zeka motoru yanıtı deserialize edilemedi. İçerik: {Content}", content);
                    return null;
                }

                var movieIds = movieDtos.Select(dto => dto.MovieId).ToList();

                _logger.LogInformation("Yapay zeka motorundan {Count} adet öneri ID'si başarıyla alındı. Kullanıcı: {UserId}", 
                    movieIds.Count, userId);

                return movieIds;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Yapay zeka motoruna bağlanırken hata oluştu. URL: {Url}, Hata: {Error}", 
                    requestUrl, ex.Message);
                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Yapay zeka motoru yanıtı JSON formatında değil. Hata: {Error}", ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Yapay zeka motoru çağrılırken beklenmeyen bir hata oluştu. URL: {Url}, Hata: {Error}", 
                    requestUrl, ex.Message);
                return null;
            }
        }
    }
}
