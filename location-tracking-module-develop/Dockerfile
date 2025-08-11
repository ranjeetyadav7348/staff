FROM mcr.microsoft.com/dotnet/core/aspnet:2.2 AS base
WORKDIR /app
EXPOSE 5004

FROM mcr.microsoft.com/dotnet/core/sdk:2.2 AS build
WORKDIR /src/LocationTrackingModule/

COPY . .

RUN dotnet restore LocationTrackingModule.csproj
RUN dotnet publish --no-restore -c Release -o /app

FROM base AS final
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "LocationTrackingModule.dll"]
