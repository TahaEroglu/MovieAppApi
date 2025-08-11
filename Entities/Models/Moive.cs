namespace Entities.Models
{
    public class Movie
    {
       
            public int Id { get; set; }
            public string Title { get; set; } = null!;
            public string Overview { get; set; } = null!;
            public DateTime ReleaseDate { get; set; }
            public double VoteAverage { get; set; }
            public string PosterPath { get; set; } = null!;
            public string BackdropPath { get; set; } = null!;

            // İstersen Genre, Cast gibi ilişkiler ekleyebilirsin
            public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
        
    }

}

