using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using DATA;
using Operations.ServiceInterface;

namespace Operations.Services
{
    public class ActorService : IActorService
    {
        private readonly AppDbContext _context;

        public ActorService(AppDbContext context)
        {
            _context = context;
        }


        public async Task AddActorsAsync(IEnumerable<Actor> actors)
        {
            var validActors = actors.Where(a => a.Id > 0).ToList();

            var existingIds = await _context.Actors.Select(a => a.Id).ToListAsync();

            var newActors = validActors.Where(a => !existingIds.Contains(a.Id)).ToList();

            if (newActors.Count > 0)
            {
                await _context.Actors.AddRangeAsync(newActors);
                await _context.SaveChangesAsync();
            }
        }


    }
}
