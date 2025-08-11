using System.Collections.Generic;
using System.Threading.Tasks;
using Entities.Models;

namespace DATA.Interface
{
    public interface IMovieRepository
    {
        IQueryable<Movie> Query();
        IQueryable<Movie> GetAll();
        IQueryable<Movie> SearchByTitle(string query);
        IQueryable<Movie> Exists(int id);
        Task AddAsync(Movie movie);
        Task SaveAsync();
        bool IsTracked(int id);
    }
}
