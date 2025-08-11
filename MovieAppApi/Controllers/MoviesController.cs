using Microsoft.AspNetCore.Mvc;
using Operations.Services;
using Entities.Models;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Entities.DTOs;
using AutoMapper;
using AutoMapper.QueryableExtensions;


namespace MovieAppApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly TMDbService _tmdbService;
        private readonly MovieService _dbMovieService;
        private readonly IMapper _mapper;
        public MoviesController(TMDbService tmdbService, MovieService dbMovieService, IMapper mapper)
        {
            _tmdbService = tmdbService;
            _dbMovieService = dbMovieService;
            _mapper = mapper;
        }

        // TMDb'den popüler filmleri getir
        [HttpGet("popular/api")]
        public async Task<IActionResult> GetPopularMoviesFromApi()
        {
            var result = await _tmdbService.GetPopularMoviesAsync();
            if (result == null) return BadRequest("TMDb API'den popüler filmler alınamadı.");
            return Ok(result);
        }

        // Veritabanından popüler filmleri getir
        [HttpGet("popular/db")]
        public async Task<IActionResult> GetPopularMoviesFromDb()
        {
            var movies = await _dbMovieService
                .GetPopularMoviesFromDb() // IQueryable<Movie>
                .Take(20)
                .ProjectTo<MovieDto>(_mapper.ConfigurationProvider) // AutoMapper kullanımı
                .ToListAsync();

            return Ok(movies);
        }


        // TMDb'de film araması yap
        [HttpGet("search")]
        public async Task<IActionResult> SearchMoviesFromApi([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest("Arama terimi boş olamaz.");

            var result = await _tmdbService.SearchMoviesAsync(query);
            if (result == null) return BadRequest("TMDb API'den arama sonucu alınamadı.");

            return Ok(result);
        }

        // Veritabanında film araması yap
        [HttpGet("search/db")]
        public async Task<IActionResult> SearchMoviesFromDb([FromQuery] string query)
        {
            var movies = await _dbMovieService.SearchMoviesFromDb(query)
    .Select(m => new MovieDto
    {
        Id = m.Id,
        Title = m.Title,
        Overview = m.Overview,
        ReleaseDate = m.ReleaseDate,
        VoteAverage = m.VoteAverage,
        PosterPath = m.PosterPath,
        BackdropPath = m.BackdropPath
    })
    .ToListAsync();

            return Ok(movies);

        }

        // TMDb'den bir filmin oyuncularını getir
        [HttpGet("{movieId}/credits")]
        public async Task<IActionResult> GetMovieCreditsFromApi(int movieId)
        {
            var credits = await _tmdbService.GetMovieCreditsAsync(movieId);
            if (credits == null)
                return NotFound("Oyuncu kadrosu bulunamadı.");

            return Ok(credits.Cast);
        }

        // Veritabanından bir filmin oyuncularını getir
        [HttpGet("{movieId}/credits/db")]
        public async Task<IActionResult> GetMovieCreditsFromDb(int movieId)
        {
            var movie = await _dbMovieService
                .GetMovieCreditsFromDb(movieId)
                .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
                .FirstOrDefaultAsync();

            if (movie == null || movie.MovieActors == null || !movie.MovieActors.Any())
                return NotFound("Oyuncu kadrosu bulunamadı.");

            var actorDtos = movie.MovieActors.Select(ma => new MovieActorDisplayDto
            {
                Name = ma.Actor.Name,
                Character = ma.Character
            }).ToList();

            return Ok(actorDtos);
        }


        // TMDb'den bir filmin fragmanını getir
        [HttpGet("{movieId}/trailer")]
        public async Task<IActionResult> GetMovieTrailerFromApi(int movieId)
        {
            var trailerLink = await _tmdbService.GetTrailerLinkAsync(movieId);
            if (trailerLink == null)
                return NotFound("Fragman bulunamadı.");

            return Ok(trailerLink);
        }

        // TMDb'den belirli sayfalar aralığındaki popüler filmleri veritabanına kaydet
        [HttpPost("sync-tmdb-to-db/{startPage}/{endPage}")]
        public async Task<IActionResult> SyncTmdbToDb(int startPage = 1, int endPage = 15)
        {
            var message = await _dbMovieService.ImportPopularMoviesFromTmdbAsync(startPage, endPage);
            return Ok(message);
        }

        // Belirli bir film ID’si için oyuncuları TMDb’den çekip veritabanına ekle
        [HttpPost("sync-credits/{movieId}")]
        public async Task<IActionResult> SyncMovieCreditsToDb(int movieId)
        {
            await _dbMovieService.AddMovieCreditsFromTmdbAsync(movieId);
            return Ok($"Film ID {movieId} için oyuncular ve rolleri veritabanına eklendi.");
        }

        // Belirli sayfalar aralığındaki tüm filmler için oyuncu verilerini TMDb’den çek ve DB’ye yaz
        [HttpPost("sync-all-credits/{startPage}/{endPage}")]
        public async Task<IActionResult> SyncAllMoviesCredits(int startPage = 1, int endPage = 5)
        {
            await _dbMovieService.SyncAllMoviesCreditsAsync(startPage, endPage);
            return Ok($"Sayfa {startPage}-{endPage} arasındaki tüm filmlerin oyuncuları senkronize edildi.");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieById(int id)
        {
            var movie = await _dbMovieService.GetMovieDetailByIdWithCacheAsync(id);

            if (movie == null)
                return NotFound();

            return Ok(movie);
        }


    }
}
