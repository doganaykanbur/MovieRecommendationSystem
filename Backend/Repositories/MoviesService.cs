using AutoMapper;
using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Backend.Services


{
    public interface IMovieService
    {
        Task<IEnumerable<FilmDto>> GetMoviesForRatingAsync(int userId);
        Task<IEnumerable<FilmDto>> GetFilmlerAsync();

        Task ImportPopularMoviesAsync();
        Task ImportTopRatedMoviesAsync();
        Task ImportPopularTvShowsAsync();
        Task ImportTopRatedTvShowsAsync();
    }
    public class MovieService : IMovieService
    {

        private readonly IFilmRepository _filmRepository;
        private readonly IPuanRepository _puanRepository;
        private readonly ITmdbService _tmdbService;
        private readonly IMapper _mapper;
        private readonly ILogger<MovieService> _logger;
        private const int MinVoteCountForRating = 1000;

        public MovieService(
            IFilmRepository filmRepository,
            IPuanRepository puanRepository,
            ITmdbService tmdbService,
            IMapper mapper,
            ILogger<MovieService> logger)
        {
            _filmRepository = filmRepository;
            _puanRepository = puanRepository;
            _tmdbService = tmdbService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<FilmDto>> GetMoviesForRatingAsync(int userId)
        {
            try
            {
                _logger.LogInformation("Getting movies for rating for user {UserId}", userId);
                
                // 1. Veritabanındaki TÜM filmleri çek
                var allMoviesInDb = (await _filmRepository.GetAllAsync()).ToList();
                _logger.LogInformation("Retrieved {Count} total movies from database", allMoviesInDb.Count);

                // 2. Kullanıcının puanladığı filmlerin ID'lerini al
                var userRatings = await _puanRepository.GetRatingsByUserIdAsync(userId);
                var ratedMovieIds = new HashSet<int>(userRatings.Select(r => r.filmId));
                _logger.LogInformation("User has rated {Count} movies", ratedMovieIds.Count);

                // 3. Kullanıcının puanlamadığı VE yüksek oy sayısına sahip filmleri filtrele
                var unratedHighQualityMovies = allMoviesInDb
                    .Where(m => !ratedMovieIds.Contains(m.FilmId) && m.VoteCount > MinVoteCountForRating)
                    .ToList();
                _logger.LogInformation("Found {Count} unrated high-quality movies", unratedHighQualityMovies.Count);

                // 4. Sonucu rastgele sırala
                var random = new Random();
                var shuffledMovies = unratedHighQualityMovies.OrderBy(m => random.Next()).ToList();
                _logger.LogInformation("Shuffled movies, preparing to map to DTOs");

                var result = _mapper.Map<IEnumerable<FilmDto>>(shuffledMovies);
                _logger.LogInformation("Successfully mapped movies to DTOs");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetMoviesForRatingAsync for user {UserId}", userId);
                throw;
            }
        }

        public async Task<IEnumerable<FilmDto>> GetFilmlerAsync()
        {
            var filmler = await _filmRepository.GetAllAsync();
            var filmlerList = filmler.ToList();

            if (!filmlerList.Any()) return new List<FilmDto>();

            var C = filmlerList.Average(f => f.OrtalamaPuan);
            var m = filmlerList.OrderByDescending(f => f.VoteCount).Take((int)(filmlerList.Count * 0.1)).LastOrDefault()?.VoteCount ?? 0;

            var sortedFilmler = filmlerList.OrderByDescending(f =>
                ((double)f.VoteCount / (f.VoteCount + m)) * f.OrtalamaPuan + ((double)m / (f.VoteCount + m)) * C
            );

            return _mapper.Map<IEnumerable<FilmDto>>(sortedFilmler);
        }

        public Task ImportPopularMoviesAsync() => ImportMediaAsync(() => _tmdbService.GetPopularMoviesAsync());
        public Task ImportTopRatedMoviesAsync() => ImportMediaAsync(() => _tmdbService.GetTopRatedMoviesAsync());
        public Task ImportPopularTvShowsAsync() => ImportMediaAsync(() => _tmdbService.GetPopularTvShowsAsync());
        public Task ImportTopRatedTvShowsAsync() => ImportMediaAsync(() => _tmdbService.GetTopRatedTvShowsAsync());

        private async Task ImportMediaAsync(Func<Task<IEnumerable<Film>>> getMediaFunc)
        {
            try
            {
                _logger.LogInformation("Medyaları içe aktarma işlemi başlıyor...");

                var mediaItems = await getMediaFunc();
                var mediaItemsList = mediaItems.ToList();
                _logger.LogInformation("TMDb'den {Count} adet içerik çekildi.", mediaItemsList.Count);

                if (!mediaItemsList.Any())
                {
                    _logger.LogWarning("TMDb'den hiçbir içerik çekilemedi. API boş bir liste döndürmüş olabilir.");
                    return;
                }

                var existingTmdbIds = await _filmRepository.GetAllTmdbIdsAsync();
                _logger.LogInformation("Veritabanında {Count} adet mevcut içerik bulundu.", existingTmdbIds.Count);

                var newItems = mediaItemsList.Where(p => !existingTmdbIds.Contains(p.TmdbId)).ToList();
                _logger.LogInformation("Veritabanına {Count} adet yeni içerik eklenecek.", newItems.Count);

                if (newItems.Any())
                {
                    await _filmRepository.AddRangeAsync(newItems);
                    _logger.LogInformation("Veritabanına {Count} adet yeni içerik başarıyla eklendi.", newItems.Count);
                }
                else
                {
                    _logger.LogInformation("Eklenecek yeni içerik yok. Veritabanı zaten güncel.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Medyaları içe aktarma işlemi sırasında bir hata oluştu.");
                throw;
            }
        }
    }
}
