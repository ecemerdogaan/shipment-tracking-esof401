FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ShipmentTracking.Api/*.csproj ShipmentTracking.Api/
RUN dotnet restore ShipmentTracking.Api/ShipmentTracking.Api.csproj

COPY ShipmentTracking.Api/ ShipmentTracking.Api/
RUN dotnet publish ShipmentTracking.Api/ShipmentTracking.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ShipmentTracking.Api.dll"]
