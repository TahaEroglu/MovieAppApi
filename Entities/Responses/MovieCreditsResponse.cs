using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Entities.Responses
{
    public class MovieCreditsResponse
    {
       
        public List<Cast> Cast { get; set; }
        public List<Crew> Crews { get; set; }
    }
}
