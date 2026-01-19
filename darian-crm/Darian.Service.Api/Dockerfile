FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 7272
EXPOSE 7272

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Darian.Service.Api/Darian.Service.Api.csproj", "Darian.Service.Api/"]
COPY ["Darian.Service.Infrastructure/Darian.Service.Infrastructure.csproj", "Darian.Service.Infrastructure/"]
COPY ["Darian.Service.Application/Darian.Service.Application.csproj", "Darian.Service.Application/"]
COPY ["Darian.Service.Domain/Darian.Service.Domain.csproj", "Darian.Service.Domain/"]
COPY ["Darian.Service.Persistence/Darian.Service.Persistence.csproj", "Darian.Service.Persistence/"]
RUN dotnet restore "Darian.Service.Api/Darian.Service.Api.csproj"
COPY . .
WORKDIR "/src/Darian.Service.Api"
RUN dotnet build "./Darian.Service.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Darian.Service.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Darian.Service.Api.dll"]
