using Entities.Responses;
using Microsoft.Extensions.Configuration;
using Operations.ServiceInterface;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;



namespace Operations.Services
{
    public class TMDbService:ITMDbService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public TMDbService(HttpClient httpClient ,IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["TMDb:ApiKey"]; // appsettings.json'dan anahtar alınıyor
        }

       
        public async Task<SearchMovieResponse?> GetPopularMoviesAsync()
        {
            var url = $"https://api.themoviedb.org/3/movie/popular?api_key={_apiKey}&language=en-US&page=1";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var jsonString = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var movieResponse = JsonSerializer.Deserialize<SearchMovieResponse>(jsonString, options);
            return movieResponse;
        }

       
        public async Task<SearchMovieResponse?> SearchMoviesAsync(string query)
        {
            var url = $"https://api.themoviedb.org/3/search/movie?api_key={_apiKey}&query={query}&language=en-US&page=1";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var jsonString = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var searchResponse = JsonSerializer.Deserialize<SearchMovieResponse>(jsonString, options);
            return searchResponse;
        }
       public async Task<MovieCreditsResponse?> GetMovieCreditsAsync(int movieId)
        {
            var url = $"https://api.themoviedb.org/3/movie/{movieId}/credits?api_key={_apiKey}&language=en-US";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<MovieCreditsResponse>(jsonString, options);
            

        }
        public async Task<string?> GetTrailerLinkAsync(int moveId)
        {
            var url = $"https://api.themoviedb.org/3/movie/{moveId}/videos?api_key={_apiKey}&language=en-US";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync();
            var options =new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var videoData = JsonSerializer.Deserialize<VideoResponse>(json, options);
            var trailer = videoData?.Results?.FirstOrDefault(v => v.Site == "YouTube" && v.Type == "Trailer");
            if (trailer == null)
                return null;
            return $"https://www.youtube.com/watch?v={trailer.Key}";
        }
        public async Task<SearchMovieResponse?> GetPopularMoviesAsync(int page)
        {
            var url = $"https://api.themoviedb.org/3/movie/popular?api_key={_apiKey}&language=en-US&page={page}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var jsonString = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<SearchMovieResponse>(jsonString, options);
        }

        public async Task<MovieResult?> GetMovieByIdAsync(int movieId)
        {
            var url = $"https://api.themoviedb.org/3/movie/{movieId}?api_key={_apiKey}&language=en-US";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;

            var jsonString = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var movie = JsonSerializer.Deserialize<MovieResult>(jsonString, options);
            return movie;
        }


    }
}
