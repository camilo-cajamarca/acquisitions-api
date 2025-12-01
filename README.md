# ApiNet10 - Acquisition Management API

This is a .NET 10 Web API for managing acquisitions. It follows Clean Architecture principles and uses CQRS with MediatR.

## Features

- **Acquisition Management**: Create, update, deactivate, and query acquisitions.
- **History Tracking**: Tracks changes to acquisitions over time.
- **Pagination**: Supports paginated queries with filtering.

## New Feature: Query All Acquisitions

A new endpoint has been added to retrieve all created acquisitions without pagination. This is useful for exports or full data views.

## Getting Started

### Prerequisites
- Docker and Docker Compose
- .NET 10 SDK (optional, for local development)

### Running with Docker

```bash
docker-compose up --build
```

The API will be available at `http://localhost:8080`.
Swagger UI: `http://localhost:8080/swagger`

## Architecture

- **ApiNet10.API**: REST API controllers and entry point.
- **ApiNet10.Application**: Business logic, CQRS handlers, DTOs, and interfaces.
- **ApiNet10.Domain**: Entities and repository interfaces.
- **ApiNet10.Infrastructure**: Data access implementation (EF Core).
