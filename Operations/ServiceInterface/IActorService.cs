using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operations.ServiceInterface
{
    public interface IActorService
    {
        Task AddActorsAsync(IEnumerable<Actor> actors);
    }
}
