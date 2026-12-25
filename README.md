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

## Centralized Logging - Bonus

Grafana Alloy discovers the Shipment Tracking API container
and forwards its structured JSON logs to Grafana Loki.

Open Grafana Explore and select Shipment Loki as the data source.

All application logs:

```logql
{service="shipment-api"}
```

Error logs:

```logql
{service="shipment-api"} | json | LogLevel="Error"
```

Warning logs:

```logql
{service="shipment-api"} | json | LogLevel="Warning"
```

## Grafana Dashboard

Username: admin

Use the password generated in the local .env file.

The dashboard and data sources are provisioned automatically.

Dashboard address:
http://localhost:3000/d/shipment-overview

## Demonstration

The application supports controlled HTTP 500 errors when
DEMO_ERRORS is enabled for local demonstration.

To generate an error:

```bash
curl 'http://localhost:5080/api/shipments?simulateError=true'
```

## Security and Limitations

Credentials are stored locally in an ignored .env file.
Services exposed to the host are restricted to localhost.
The Docker socket is used by Alloy for local log collection.
Loki uses temporary local storage for this educational demo.

