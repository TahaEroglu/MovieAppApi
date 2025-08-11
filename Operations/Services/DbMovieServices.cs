using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Entities.Responses;
using Microsoft.EntityFrameworkCore;
using DATA;
using Operations.ServiceInterface;  
using DATA.Interface;
using Microsoft.Extensions.Caching.Memory;
using Entities.DTOs;
using AutoMapper;

namespace Operations.Services
{
    public class MovieService:IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly ITMDbService _tmdbService;
        private readonly IActorService _actorService;
        private readonly IMovieActorService _movieActorService;
        private readonly IActorRepository _actorRepository;
        private readonly IMovieActorRepository _movieActorRepository;
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IMapper _mapper;

        public MovieService(
            IMovieRepository movieRepository,
            ITMDbService tmdbService,
            IActorService actorService,
            IMovieActorService movieActorService,
            IActorRepository actorRepository,
            IMovieActorRepository movieActorRepository,
            AppDbContext context,
            IMemoryCache cache,
             IMapper mapper)
        {
            _movieRepository = movieRepository;
            _tmdbService = tmdbService;
            _actorService = actorService;
            _movieActorService = movieActorService;
            _actorRepository = actorRepository;
            _movieActorRepository = movieActorRepository;
            _context = context;
            _cache = cache;
            _mapper = mapper;
        }

       

        public IQueryable<Movie> GetPopularMoviesFromDb()
        {
            return _movieRepository
                .Query()
                .Where(m => m.VoteAverage >= 7 && // 7 ve üzeri oy alan filmler
                !string.IsNullOrWhiteSpace(m.Overview)&&
                !string.IsNullOrEmpty(m.PosterPath) 
                )

                .OrderByDescending(m => m.VoteAverage);
        }

        public IQueryable<Movie> SearchMoviesFromDb(string query)
        {
            query = query.ToLower();
            return _movieRepository
       .Query()
       .Include(m => m.MovieActors)
           .ThenInclude(ma => ma.Actor)
       .Where(m =>
           m.Title.ToLower().Contains(query) ||
           m.Overview.ToLower().Contains(query) ||
           m.MovieActors.Any(ma => ma.Actor.Name.ToLower().Contains(query))
       );
        }

        public IQueryable<Movie> GetMovieCreditsFromDb(int movieId)
        {
            return _movieRepository
                .Query()
                .Where(m => m.Id == movieId);
        }

       

        public async Task AddMoviesAsync(List<Movie> movies)
        {
            var existingMovieIds = _movieRepository
                .Query()
                .Select(m => m.Id)
                .ToHashSet();

            foreach (var movie in movies)
            {
                if (!existingMovieIds.Contains(movie.Id))
                {
                    await _movieRepository.AddAsync(movie);
                }
            }

            await _movieRepository.SaveAsync();
        }

        public async Task AddMoviesFromTmdbAsync(IEnumerable<MovieResult> tmdbMovies)
        {
            var movies = tmdbMovies.Select(ConvertToMovie).ToList();
            await AddMoviesAsync(movies);
        }

        public async Task<string> ImportPopularMoviesFromTmdbAsync(int startPage, int endPage)
        {
            var allMovies = new List<MovieResult>();

            for (int page = startPage; page <= endPage; page++)
            {
                var result = await _tmdbService.GetPopularMoviesAsync(page);
                if (result?.Results != null)
                {
                    allMovies.AddRange(result.Results);
                }
                else
                {
                    break;
                }

                await Task.Delay(300); // API'yı zorlamamak için
            }

            var existingMovieIds = _movieRepository
                .Query()
                .Select(m => m.Id)
                .ToHashSet();

            int newMovieCount = allMovies.Count(m => !existingMovieIds.Contains(m.Id));

            await AddMoviesFromTmdbAsync(allMovies);

            return $"{newMovieCount} yeni film veritabanına eklendi. {allMovies.Count - newMovieCount} tanesi zaten vardı.";
        }

        public async Task AddMovieCreditsFromTmdbAsync(int movieId)
        {
            var movieInDb = await _movieRepository.Query().FirstOrDefaultAsync(m => m.Id == movieId);
            if (movieInDb == null)
            {
                var tmdbMovie = await _tmdbService.GetMovieByIdAsync(movieId);
                if (tmdbMovie != null)
                {
                    var movie = ConvertToMovie(tmdbMovie);
                    await _movieRepository.AddAsync(movie);
                    await _movieRepository.SaveAsync();
                }
                else
                {
                    return; // TMDb'den film gelmiyorsa devam etmeye gerek yok
                }
            }
            var credits = await _tmdbService.GetMovieCreditsAsync(movieId);
            if (credits?.Cast == null || credits.Cast.Count == 0)
                return;

            var actors = credits.Cast.Select(c => new Actor
            {
                Id = c.Cast_Id,
                Name = c.Name,
                ProfilePath = c.Profile_Path ?? ""
            }).ToList();

            await _actorService.AddActorsAsync(actors);

            foreach (var cast in credits.Cast)
            {
                if (cast.Cast_Id <= 0)
                    continue;

                await _movieActorService.AddMovieActorAsync(
                    movieId,
                    cast.Cast_Id,
                    cast.Character ?? ""
                );
            }
        }

        public async Task SyncAllMoviesCreditsAsync(int startPage, int endPage)
        {
            var allMovies = new List<MovieResult>();

            for (int page = startPage; page <= endPage; page++)
            {
                var result = await _tmdbService.GetPopularMoviesAsync(page);
                if (result?.Results != null)
                    allMovies.AddRange(result.Results);
                else
                    break;

                await Task.Delay(300); // API’yı zorlamamak için
            }

            foreach (var movie in allMovies)
            {
                await AddMovieCreditsFromTmdbAsync(movie.Id);
            }
        }

        public async Task AddActorsAndMovieActorsAsync(int movieId, List<Cast> castList)
        {
            var movie = await _context.Movies.FindAsync(movieId);
            if (movie == null) return;

            foreach (var cast in castList)
            {
                // Aynı isimde oyuncu daha önce eklenmiş mi kontrol et
                var existingActor = await _context.Actors
                    .FirstOrDefaultAsync(a => a.Name.ToLower() == cast.Name.ToLower());

                if (existingActor == null)
                {
                    // Yeni actor oluştur
                    existingActor = new Actor
                    {
                        Name = cast.Name,
                        ProfilePath = cast.Profile_Path
                    };

                    await _context.Actors.AddAsync(existingActor);
                    await _context.SaveChangesAsync(); // actor kaydını al ki ID oluşsun
                }

                // Aynı MovieId ve ActorId zaten var mı kontrol et (duplicate önleme)
                bool alreadyExists = await _context.MovieActors
                    .AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == existingActor.Id);

                if (!alreadyExists)
                {
                    var movieActor = new MovieActor
                    {
                        MovieId = movieId,
                        ActorId = existingActor.Id,
                        Character = cast.Character
                    };

                    await _context.MovieActors.AddAsync(movieActor);
                }
            }

            await _context.SaveChangesAsync(); // MovieActor eklemelerini kaydet
        }

        // --- Yardımcı metod ---
        private Movie ConvertToMovie(MovieResult tmdbMovie)
        {
            return new Movie
            {
                Id = tmdbMovie.Id,
                Title = tmdbMovie.Title,
                Overview = tmdbMovie.Overview,
                ReleaseDate = DateTime.TryParse(tmdbMovie.Release_Date, out var date)
                    ? date.ToUniversalTime()
                    : DateTime.MinValue,
                VoteAverage = tmdbMovie.Vote_Average,
                PosterPath = tmdbMovie.Poster_Path ?? "",
                BackdropPath = tmdbMovie.Backdrop_Path ?? ""
            };
        }

        public async Task<MovieDetailDto?> GetMovieDetailByIdWithCacheAsync(int movieId)
        {
            string cacheKey = $"movie_detail_{movieId}";

            // 1. Cache kontrolü
            if (_cache.TryGetValue(cacheKey, out MovieDetailDto cachedDto))
            {
                Console.WriteLine(">>> Cache'ten veri döndü!");
                return cachedDto;
            }

            // 2. Veritabanından veriyi çek
            var movie = await _movieRepository
                .Query()
                .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie == null)
                return null;

            // 3. Mapping: Movie → MovieDetailDto
            var dto = _mapper.Map<MovieDetailDto>(movie);

            // 4. Cache’e ata
            _cache.Set(cacheKey, dto, TimeSpan.FromMinutes(10));
            Console.WriteLine(">>> Veritabanından alındı ve cache'e eklendi!");

            return dto;
        }


    }
}
