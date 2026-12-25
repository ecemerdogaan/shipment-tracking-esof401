# Shipment Tracking API

ESOF401 - Software Deployment and Maintenance Final Project

## Project Overview

A lightweight shipment tracking REST API built with ASP.NET Core and .NET 10.
The project demonstrates containerization, continuous integration,
automated testing, and application monitoring.

## Technologies

- ASP.NET Core / .NET 10
- xUnit
- Docker and Docker Compose
- GitHub Actions
- Prometheus
- Grafana

## Requirements

- Docker Desktop or Docker Engine with Compose
- .NET 10 SDK for local development

## Run with Docker

Create a local Grafana password:

```bash
echo "GRAFANA_ADMIN_PASSWORD=$(openssl rand -hex 12)" > .env
```

Start the services:

```bash
docker compose up -d --build
```

## Service Addresses

| Service | Address |
|---|---|
| API | http://localhost:5080 |
| Prometheus | http://localhost:9090 |
| Grafana | http://localhost:3000 |

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /health | Application health status |
| GET | /api/shipments | List shipments |
| POST | /api/shipments | Create shipment |
| GET | /metrics | Prometheus metrics |

## Example Request

```bash
curl -X POST http://localhost:5080/api/shipments \
  -H "Content-Type: application/json" \
  -d '{"customer":"Demo Customer","destination":"Gebze","boxCount":100}'
```

## Testing

```bash
dotnet test
```

## CI/CD

GitHub Actions automatically restores dependencies, builds the
application, runs automated tests, builds the Docker image,
and performs a container health check.

## Monitoring

Prometheus scrapes the API metrics every five seconds.
Grafana provides visualization of application metrics.

## Limitations

Shipment records are stored in memory and are lost when
the API restarts. Simulated errors are enabled for local
demonstration only and should be disabled outside testing.

## Stop the Services

```bash
docker compose down
```
