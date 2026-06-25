# FleetMaster AI

AI-powered logistics and fleet management platform for transport companies, shipping companies, fleet operators, and logistics service providers.

## Platform Scope

FleetMaster AI is designed as a cloud-native, microservices-based enterprise platform with fleet, driver, trip, tracking, maintenance, billing, tender, notification, and AI services.

## Repository Structure

```text
backend/
  building-blocks/
  services/
    identity/
    driver/
    fleet/
    service-template/
frontend/
infrastructure/
  docker/
  kubernetes/
docs/
tests/
scripts/
.github/
```

## Phase Plan

| Phase | Deliverables |
| --- | --- |
| 1 | Identity Service, Driver Service, Fleet Service |
| 2 | Trip Service, Billing Service, Notification Service |
| 3 | Tracking Service, Kafka Integration, Redis Integration |
| 4 | Kubernetes Deployment, Azure Deployment |
| 5 | AI Assistant, Tender Analyzer, Predictive Maintenance |

## Local Dependencies

```powershell
docker compose -f infrastructure/docker/docker-compose.yml up -d
```

## Engineering Standards

- .NET 8, ASP.NET Core Web API, EF Core, MediatR, FluentValidation.
- Angular 18, Angular Material, RxJS, TypeScript.
- Clean Architecture, DDD, CQRS, and Kafka-based event integration.
- REST APIs only with Swagger/OpenAPI, JWT security, versioning, rate limiting, correlation IDs, and global exception handling.
- Unit, integration, and API test coverage target: 80% minimum.
- Kubernetes manifests must include Deployment, Service, Ingress, ConfigMap, Secret, health checks, and HPA.
