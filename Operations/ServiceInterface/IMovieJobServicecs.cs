using System.Threading.Tasks;

namespace Operations.ServiceInterface
{
    public interface IMovieJobService
    {
        Task SyncPopularMoviesDaily();
    }
}
