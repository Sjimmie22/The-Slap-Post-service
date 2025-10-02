FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Kopieer het .csproj bestand correct (geen submap nodig)
COPY ["postService.csproj", "./"]

# Herstel de dependencies
RUN dotnet restore "postService.csproj"

# Kopieer de rest van de bestanden en bouw de applicatie
COPY . .
RUN dotnet build "postService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "postService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "postService.dll"]
