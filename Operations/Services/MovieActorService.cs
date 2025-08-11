using System.Threading.Tasks;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using DATA;
using Operations.ServiceInterface;

namespace Operations.Services
{
    public class MovieActorService : IMovieActorService
    {
        private readonly AppDbContext _context;

        public MovieActorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddMovieActorAsync(int movieId, int actorId, string character)
        {
            if (actorId <= 0)
                throw new ArgumentException("ActorId geçerli değil");

            var actor = await _context.Actors.FindAsync(actorId);
            if (actor == null)
                throw new InvalidOperationException("Actor veritabanında bulunamadı");

            // Aynı MovieId ve ActorId ile kayıt var mı kontrol et
            var exists = await _context.MovieActors
                .AnyAsync(ma => ma.MovieId == movieId && ma.ActorId == actorId);

            if (exists)
                return; // Zaten varsa ekleme

            var movieActor = new MovieActor
            {
                MovieId = movieId,
                ActorId = actorId,
                Character = character
            };

            await _context.MovieActors.AddAsync(movieActor);
            await _context.SaveChangesAsync();
        }

    }
}
