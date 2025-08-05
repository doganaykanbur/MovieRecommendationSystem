using Backend.DTOs;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IDataForTrainingService
    {
        Task<TrainingDatasetDto> GetTrainingDataAsync();
    }
}