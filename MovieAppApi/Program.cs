using Operations.Services;
using DATA;
using Microsoft.EntityFrameworkCore;
using DATA.Repositories;
using Data.Repositories;
using Operations.ServiceInterface;
using DATA.Interface;
using Operations.MappingProfiles;
using Hangfire;
using Hangfire.MemoryStorage; // Test için hafýza tabanlý storage

var builder = WebApplication.CreateBuilder(args);

// Controller ve Swagger ayarlarý
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// TMDbService için HttpClient tanýmý
builder.Services.AddHttpClient<ITMDbService, TMDbService>(); // Interface ile birlikte tanýmlandý

// DbContext için PostgreSQL baðlantýsý
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository ve Service kayýtlarý
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IActorRepository, ActorRepository>();
builder.Services.AddScoped<IMovieActorRepository, MovieActorRepository>();

builder.Services.AddScoped<IMovieService, MovieService>();         // MovieService interface olarak eklendi
builder.Services.AddScoped<IActorService, ActorService>();
builder.Services.AddScoped<IMovieActorService, MovieActorService>();
builder.Services.AddScoped<IMovieJobService, MovieJobService>();


builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddMemoryCache();

// Hangfire servisleri (MemoryStorage sadece test içindir)
builder.Services.AddHangfire(config =>
{
    config.UseMemoryStorage();
});

builder.Services.AddHangfireServer();

var app = builder.Build();

// Geliþtirme ortamý için Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.UseHangfireDashboard(); // Hangfire dashboard middleware

// RecurringJob tanýmý
RecurringJob.AddOrUpdate<IMovieJobService>(
    "tmdb-sync-job",
    x => x.SyncPopularMoviesDaily(),
    "10 13 * * *", // 13:10 UTC
    TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time")  // Türkiye saati
);

app.MapControllers();
app.Run();
