using System.Threading.Tasks;
using Entities.Responses;

namespace Operations.ServiceInterface
{
    public interface ITMDbService
    {
        Task<SearchMovieResponse?> GetPopularMoviesAsync();
        Task<SearchMovieResponse?> GetPopularMoviesAsync(int page);
        Task<SearchMovieResponse?> SearchMoviesAsync(string query);
        Task<MovieCreditsResponse?> GetMovieCreditsAsync(int movieId);
        Task<string?> GetTrailerLinkAsync(int movieId);
        Task<MovieResult?> GetMovieByIdAsync(int movieId);
    }
}
