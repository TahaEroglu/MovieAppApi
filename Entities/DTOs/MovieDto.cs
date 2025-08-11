using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.DTOs
{
    public class MovieDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Overview { get; set; } = null!;
        public DateTime ReleaseDate { get; set; }
        public double VoteAverage { get; set; }
        public string PosterPath { get; set; } = null!;
        public string BackdropPath { get; set; } = null!;
    }
}
