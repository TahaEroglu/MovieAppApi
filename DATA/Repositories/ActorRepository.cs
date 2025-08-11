using DATA;
using DATA.Interface;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly AppDbContext _context;

        public ActorRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Actor> GetById(int actorId)
        {
            return _context.Actors.Where(a => a.Id == actorId);
        }

        public async Task AddAsync(Actor actor)
        {
            await _context.Actors.AddAsync(actor);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
