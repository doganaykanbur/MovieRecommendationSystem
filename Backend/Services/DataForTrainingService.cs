using AutoMapper;
using Backend.DTOs;
using Backend.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public class DataForTrainingService : IDataForTrainingService
    {
        private readonly IPuanRepository _puanRepository;
        private readonly IFilmRepository _filmRepository;
        private readonly IMapper _mapper;

        public DataForTrainingService(IPuanRepository puanRepository, IFilmRepository filmRepository, IMapper mapper)
        {
            _puanRepository = puanRepository;
            _filmRepository = filmRepository;
            _mapper = mapper;
        }

        public async Task<TrainingDatasetDto> GetTrainingDataAsync()
        {
            var allRatings = await _puanRepository.GetAllAsync();
            var allMovies = await _filmRepository.GetAllAsync();

            var trainingDataset = new TrainingDatasetDto
            {
                Ratings = _mapper.Map<List<TrainingRatingDto>>(allRatings),
                Movies = _mapper.Map<List<TrainingMovieDto>>(allMovies)
            };

            return trainingDataset;
        }
    }
}
