using Backend.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Backend.Services
{
    public class TmdbService : ITmdbService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<TmdbService> _logger;

        public TmdbService(HttpClient httpClient, IConfiguration configuration, ILogger<TmdbService> logger)
        {
            _httpClient = httpClient;
            _apiKey = configuration["TMDb:ApiKey"];
            _logger = logger;
        }

        public Task<IEnumerable<Film>> GetPopularMoviesAsync() => GetMediaListAsync("movie/popular", "movie", 1);
        public Task<IEnumerable<Film>> GetTopRatedMoviesAsync(int pageCount = 5) => GetMediaListAsync("movie/top_rated", "movie", pageCount);
        public Task<IEnumerable<Film>> GetPopularTvShowsAsync() => GetMediaListAsync("tv/popular", "tv", 1);
        public Task<IEnumerable<Film>> GetTopRatedTvShowsAsync() => GetMediaListAsync("tv/top_rated", "tv", 5);

        private async Task<IEnumerable<Film>> GetMediaListAsync(string endpoint, string mediaType, int pageCount)
        {
            var allMedia = new List<Film>();
            for (int page = 1; page <= pageCount; page++)
            {
                var mediaFromPage = await GetMediaAsync($"{endpoint}?page={page}", mediaType);
                allMedia.AddRange(mediaFromPage);
            }
            return allMedia;
        }

        private async Task<IEnumerable<Film>> GetMediaAsync(string endpoint, string mediaType)
        {
            var listRequestUrl = $"{endpoint}{(endpoint.Contains("?") ? "&" : "?")}api_key={_apiKey}&language=tr-TR";
            var listResponse = await _httpClient.GetAsync(listRequestUrl);
            if (!listResponse.IsSuccessStatusCode) return new List<Film>();

            var listContent = await listResponse.Content.ReadAsStringAsync();
            var tmdbListResponse = JsonConvert.DeserializeObject<TmdbPagedResponse<TmdbMediaResult>>(listContent);

            var filmList = new List<Film>();

            foreach (var m in tmdbListResponse.Results)
            {
                // Önce Türkçe detay isteği at
                var detailRequestUrlTr = $"{mediaType}/{m.Id}?api_key={_apiKey}&language=tr-TR&append_to_response=videos,credits";
                var detailResponseTr = await _httpClient.GetAsync(detailRequestUrlTr);
                string trailerKey = null;
                TmdbMediaResult detailResult = null;
                if (detailResponseTr.IsSuccessStatusCode)
                {
                    var detailContentTr = await detailResponseTr.Content.ReadAsStringAsync();
                    detailResult = JsonConvert.DeserializeObject<TmdbMediaResult>(detailContentTr);
                    trailerKey = detailResult.Videos?.Results?.FirstOrDefault(v => v.Site == "YouTube" && v.Type == "Trailer")?.Key;
                }
                // Eğer Türkçe'de trailer yoksa İngilizce dene
                if (string.IsNullOrEmpty(trailerKey))
                {
                    var detailRequestUrlEn = $"{mediaType}/{m.Id}?api_key={_apiKey}&language=en-US&append_to_response=videos,credits";
                    var detailResponseEn = await _httpClient.GetAsync(detailRequestUrlEn);
                    if (detailResponseEn.IsSuccessStatusCode)
                    {
                        var detailContentEn = await detailResponseEn.Content.ReadAsStringAsync();
                        detailResult = JsonConvert.DeserializeObject<TmdbMediaResult>(detailContentEn);
                        trailerKey = detailResult.Videos?.Results?.FirstOrDefault(v => v.Site == "YouTube" && v.Type == "Trailer")?.Key;
                    }
                }
                if (detailResult == null) continue;
                var director = detailResult.Credits?.Crew?.FirstOrDefault(c => c.Job == "Director")?.Name;
                var cast = string.Join(", ", detailResult.Credits?.Cast?.Take(3).Select(c => c.Name) ?? new List<string>());
                filmList.Add(new Film
                {
                    TmdbId = detailResult.Id,
                    Baslik = mediaType == "movie" ? detailResult.Title : detailResult.Name,
                    Ozet = detailResult.Overview,
                    AfisPath = detailResult.PosterPath,
                    CikisTarihi = mediaType == "movie" ? detailResult.ReleaseDate : detailResult.FirstAirDate,
                    OrtalamaPuan = detailResult.VoteAverage,
                    VoteCount = detailResult.VoteCount,
                    MediaType = mediaType,
                    Genres = string.Join(", ", detailResult.Genres?.Select(g => g.Name) ?? new List<string>()),
                    Director = director,
                    Cast = cast,
                    TrailerKey = trailerKey
                });
            }
            return filmList;
        }
    }

    // TMDb'den gelen JSON yanıtını modellemek için yardımcı sınıflar
    public class TmdbPagedResponse<T> { public List<T> Results { get; set; } }
    public class TmdbMediaResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Overview { get; set; }
        [JsonProperty("poster_path")] public string PosterPath { get; set; }
        [JsonProperty("release_date")] public System.DateTime? ReleaseDate { get; set; }
        [JsonProperty("first_air_date")] public System.DateTime? FirstAirDate { get; set; }
        [JsonProperty("vote_average")] public double VoteAverage { get; set; }
        [JsonProperty("vote_count")] public int VoteCount { get; set; }
        public List<TmdbGenre> Genres { get; set; } // Detay isteğinden gelir
        public TmdbVideoResponse Videos { get; set; }
        public TmdbCreditsResponse Credits { get; set; }
    }
    public class TmdbGenre { public int Id { get; set; } public string Name { get; set; } }
    public class TmdbVideoResponse { public List<TmdbVideo> Results { get; set; } }
    public class TmdbVideo { public string Key { get; set; } public string Site { get; set; } public string Type { get; set; } }
    public class TmdbCreditsResponse { public List<TmdbCast> Cast { get; set; } public List<TmdbCrew> Crew { get; set; } }
    public class TmdbCast { public string Name { get; set; } }
    public class TmdbCrew { public string Name { get; set; } public string Job { get; set; } }
}