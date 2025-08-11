using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DATA.Interface;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace DATA.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }
        public IQueryable<Movie> Query()
        {
            return _context.Movies.Include(m => m.MovieActors).ThenInclude(ma => ma.Actor);
        }
        public IQueryable<Movie> GetAll()
        {
            return _context.Movies;
        }

        public IQueryable<Movie> SearchByTitle(string query)
        {
            return _context.Movies
                .Where(m => m.Title.Contains(query));
        }


        public bool IsTracked(int id)
        {
            return _context.ChangeTracker
                .Entries<Movie>()
                .Any(e => e.Entity.Id == id);
        }

        public IQueryable<Movie> Exists(int id)
        {
            return _context.Movies.Where(m => m.Id == id);
        }

        public async Task AddAsync(Movie movie)
        {
            // Eğer EF bu Id'ye sahip bir entity'i zaten takip ediyorsa detach et
            var trackedEntity = _context.ChangeTracker
                .Entries<Movie>()
                .FirstOrDefault(e => e.Entity.Id == movie.Id);

            if (trackedEntity != null)
            {
                trackedEntity.State = EntityState.Detached;
            }

            // Eğer veritabanında yoksa ekle
            var exists = await _context.Movies.AnyAsync(m => m.Id == movie.Id);
            if (!exists)
            {
                await _context.Movies.AddAsync(movie);
            }
        }


        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
