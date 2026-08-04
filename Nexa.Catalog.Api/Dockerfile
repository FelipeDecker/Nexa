FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Nexa.Catalog.Api/Nexa.Catalog.Api.csproj", "Nexa.Catalog.Api/"]
RUN dotnet restore "Nexa.Catalog.Api/Nexa.Catalog.Api.csproj"
COPY ["Nexa.Catalog.Api/", "Nexa.Catalog.Api/"]
WORKDIR "/src/Nexa.Catalog.Api"
RUN dotnet build "Nexa.Catalog.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Nexa.Catalog.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Nexa.Catalog.Api.dll"]
