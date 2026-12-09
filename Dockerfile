FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]

COPY ["src/Finaura.Api/Finaura.Api.csproj", "src/Finaura.Api/"]
COPY ["src/Finaura.Application/Finaura.Application.csproj", "src/Finaura.Application/"]
COPY ["src/Finaura.Domain/Finaura.Domain.csproj", "src/Finaura.Domain/"]
COPY ["src/Finaura.Infrastructure/Finaura.Infrastructure.csproj", "src/Finaura.Infrastructure/"]
COPY ["src/Finaura.ServiceDefaults/Finaura.ServiceDefaults.csproj", "src/Finaura.ServiceDefaults/"]

RUN dotnet restore "src/Finaura.Api/Finaura.Api.csproj"

COPY . .

RUN dotnet publish "src/Finaura.Api/Finaura.Api.csproj" \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

RUN mkdir -p /app/imports && chown app:app /app/imports

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "Finaura.Api.dll"]