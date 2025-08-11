using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Models
{

        public class Actor
        {
            public int Id { get; set; }
            public string Name { get; set; } = null!;
            public string ProfilePath { get; set; } = null!;

            public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
        }
    

}
