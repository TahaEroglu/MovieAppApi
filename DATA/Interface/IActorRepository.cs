using Entities.Models;

namespace DATA.Interface
{
    public interface IActorRepository
    {
        IQueryable<Actor> GetById(int actorId);
        Task AddAsync(Actor actor);
        Task SaveAsync();
    }
}
