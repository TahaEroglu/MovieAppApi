using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Entities.DTOs;
using Entities.Responses;

namespace Operations.ServiceInterface
{
    public interface IMovieService
    {
        IQueryable<Movie> GetPopularMoviesFromDb();
        IQueryable<Movie> SearchMoviesFromDb(string query);
        IQueryable<Movie> GetMovieCreditsFromDb(int movieId);

        Task AddMoviesAsync(List<Movie> movies);
        Task AddMoviesFromTmdbAsync(IEnumerable<MovieResult> tmdbMovies);
        Task<string> ImportPopularMoviesFromTmdbAsync(int startPage, int endPage);
        Task AddMovieCreditsFromTmdbAsync(int movieId);
        Task SyncAllMoviesCreditsAsync(int startPage, int endPage);
        Task AddActorsAndMovieActorsAsync(int movieId, List<Cast> castList);
        Task<MovieDetailDto?> GetMovieDetailByIdWithCacheAsync(int movieId);
    }
}
