using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Backend.Helpers
{
    public class TrailerKeyUpdater
    {
        private readonly ApplicationDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<TrailerKeyUpdater> _logger;

        public TrailerKeyUpdater(ApplicationDbContext context, HttpClient httpClient, string apiKey, ILogger<TrailerKeyUpdater> logger)
        {
            _context = context;
            _httpClient = httpClient;
            _apiKey = apiKey;
            _logger = logger;
        }

        public async Task UpdateAllMissingTrailerKeysAsync()
        {
            var films = await _context.Filmler.Where(f => f.TrailerKey == null || f.TrailerKey == "").ToListAsync();
            foreach (var film in films)
            {
                string trailerKey = null;
                // Önce Türkçe dene
                var detailUrlTr = $"https://api.themoviedb.org/3/{film.MediaType}/{film.TmdbId}?api_key={_apiKey}&language=tr-TR&append_to_response=videos";
                var responseTr = await _httpClient.GetAsync(detailUrlTr);
                if (responseTr.IsSuccessStatusCode)
                {
                    var contentTr = await responseTr.Content.ReadAsStringAsync();
                    var detailResult = JsonConvert.DeserializeObject<TmdbMediaResult>(contentTr);
                    trailerKey = detailResult.Videos?.Results?.FirstOrDefault(v => v.Site == "YouTube" && v.Type == "Trailer")?.Key;
                }
                // Türkçe'de yoksa İngilizce dene
                if (string.IsNullOrEmpty(trailerKey))
                {
                    var detailUrlEn = $"https://api.themoviedb.org/3/{film.MediaType}/{film.TmdbId}?api_key={_apiKey}&language=en-US&append_to_response=videos";
                    var responseEn = await _httpClient.GetAsync(detailUrlEn);
                    if (responseEn.IsSuccessStatusCode)
                    {
                        var contentEn = await responseEn.Content.ReadAsStringAsync();
                        var detailResult = JsonConvert.DeserializeObject<TmdbMediaResult>(contentEn);
                        trailerKey = detailResult.Videos?.Results?.FirstOrDefault(v => v.Site == "YouTube" && v.Type == "Trailer")?.Key;
                    }
                }
                if (!string.IsNullOrEmpty(trailerKey))
                {
                    film.TrailerKey = trailerKey;
                    _logger.LogInformation($"FilmId: {film.FilmId}, TmdbId: {film.TmdbId}, TrailerKey güncellendi: {trailerKey}");
                }
                else
                {
                    _logger.LogWarning($"FilmId: {film.FilmId}, TmdbId: {film.TmdbId}, Trailer bulunamadı.");
                }
            }
            await _context.SaveChangesAsync();
        }

        // TMDb yanıtı için yardımcı sınıf
        public class TmdbMediaResult
        {
            public TmdbVideoResponse Videos { get; set; }
        }
        public class TmdbVideoResponse { public List<TmdbVideo> Results { get; set; } }
        public class TmdbVideo { public string Key { get; set; } public string Site { get; set; } public string Type { get; set; } }
    }
} 