using Entities.Models;

namespace DATA.Interface
{
    public interface IMovieActorRepository
    {
        Task<bool> ExistsAsync(int movieId, int actorId);
        Task AddAsync(MovieActor movieActor);
        Task SaveAsync();
    }
}
