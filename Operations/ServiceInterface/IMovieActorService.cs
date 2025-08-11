using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.ServiceInterface
{
    public interface IMovieActorService
    {
        Task AddMovieActorAsync(int movieId, int actorId, string character);
    }
}
