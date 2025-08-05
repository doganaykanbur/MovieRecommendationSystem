using System.Collections.Generic;
using System.Threading.Tasks;

namespace Backend.Services
{
    public interface IRecommendationService
    {
        Task<IEnumerable<int>> GetRecommendationIdsForUserAsync(int userId);
    }
}
