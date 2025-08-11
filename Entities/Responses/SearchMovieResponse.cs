namespace Entities.Responses
{
    public class SearchMovieResponse
    {
        public int Page { get; set; }
        public List<MovieResult> Results { get; set; }
        public int Total_Pages { get; set; }
        public int Total_Results { get; set; }
    }
}
