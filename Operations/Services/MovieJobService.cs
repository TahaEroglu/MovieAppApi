using System;
using System.Threading.Tasks;
using Operations.ServiceInterface;

namespace Operations.Services
{
    public class MovieJobService : IMovieJobService
    {
        private readonly IMovieService _movieService;

        public MovieJobService(IMovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task SyncPopularMoviesDaily()
        {
            Console.WriteLine($">>> TMDb senkronizasyon başladı: {DateTime.Now}");

            await _movieService.ImportPopularMoviesFromTmdbAsync(startPage: 1, endPage: 2);

            Console.WriteLine($">>> TMDb senkronizasyon tamamlandı: {DateTime.Now}");
        }
    }
}
