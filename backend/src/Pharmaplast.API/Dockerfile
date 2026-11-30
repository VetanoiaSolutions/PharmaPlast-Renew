# Build context = repository ROOT:  docker build -f src/Pharmaplast.API/Dockerfile -t pharmaplast-api .
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/Pharmaplast.API/Pharmaplast.API.csproj", "src/Pharmaplast.API/"]
COPY ["src/Pharmaplast.Application/Pharmaplast.Application.csproj", "src/Pharmaplast.Application/"]
COPY ["src/Pharmaplast.Domain/Pharmaplast.Domain.csproj", "src/Pharmaplast.Domain/"]
COPY ["src/Pharmaplast.Infrastructure/Pharmaplast.Infrastructure.csproj", "src/Pharmaplast.Infrastructure/"]
RUN dotnet restore "src/Pharmaplast.API/Pharmaplast.API.csproj"
COPY src/ src/
RUN dotnet publish "src/Pharmaplast.API/Pharmaplast.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
ENTRYPOINT ["dotnet", "Pharmaplast.API.dll"]
