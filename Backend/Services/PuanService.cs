using AutoMapper;
using Backend.DTOs;
using Backend.Models;
using Backend.Repositories;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public class PuanService : IPuanService
    {
        private readonly IPuanRepository _puanRepository;
        private readonly ILogger<PuanService> _logger;
        private readonly IMapper _mapper;

        public PuanService(IPuanRepository puanRepository, ILogger<PuanService> logger, IMapper mapper)
        {
            _puanRepository = puanRepository;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RatedMovieDto>> GetRatedMoviesForUserAsync(int userId)
        {
            return await _puanRepository.GetRatingsByUserIdAsync(userId);
        }

        public async Task<Puan> PuanVerAsync(int kullaniciId, YeniPuanDto yeniPuanDto)
        {
            var mevcutPuan = await _puanRepository.GetPuanAsync(kullaniciId, yeniPuanDto.FilmId);

            if (mevcutPuan != null)
            {
                return await _puanRepository.UpdatePuanAsync(mevcutPuan.PuanId, yeniPuanDto.Puan);
            }
            else
            {
                var yeniPuan = _mapper.Map<Puan>(yeniPuanDto);
                yeniPuan.KullaniciId = kullaniciId;
                return await _puanRepository.AddPuanAsync(yeniPuan);
            }
        }
    }
}