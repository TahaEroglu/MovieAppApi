# Build aşaması (SDK imajı ile)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

COPY *.sln .
COPY MovieAppApi/*.csproj ./MovieAppApi/
COPY DATA/*.csproj ./DATA/
COPY Entities/*.csproj ./Entities/
COPY Operations/*.csproj ./Operations/

RUN dotnet restore

COPY . .
WORKDIR /app/MovieAppApi
RUN dotnet publish -c Release -o out

# Çalışma aşaması (runtime imajı ile)
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Uygulamanın 80 portunda dinlemesini sağlar
ENV ASPNETCORE_URLS=http://+:80

COPY --from=build /app/MovieAppApi/out .

ENTRYPOINT ["dotnet", "MovieAppApi.dll"]
