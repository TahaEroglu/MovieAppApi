using DATA;
using DATA.Interface;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories
{
    public class MovieActorRepository : IMovieActorRepository
    {
        private readonly AppDbContext _context;

        public MovieActorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(int movieId, int actorId)
        {
            return await _context.MovieActors.AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);
        }

        public async Task AddAsync(MovieActor movieActor)
        {
            await _context.MovieActors.AddAsync(movieActor);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
