# Architecture

## Architecture Style

FleetMaster AI uses Clean Architecture, Domain Driven Design, CQRS, and Event Driven Architecture.

Each microservice owns its data and exposes REST APIs. Cross-service workflows use Kafka events instead of direct database sharing.

## Service Boundary Model

| Service | Primary Store | Secondary Store | Main Responsibilities |
| --- | --- | --- | --- |
| Identity | SQL Server | Redis | Authentication, authorization, JWT, roles |
| Driver | SQL Server | MongoDB audit events | Driver registration, documents, ratings, history |
| Fleet | SQL Server | MongoDB audit events | Vehicles, documents, insurance, permits, fitness |
| Trip | SQL Server | Redis | Trips, assignments, trip status |
| Tracking | MongoDB | Redis | GPS logs, telemetry, live vehicle locations |
| Maintenance | SQL Server | MongoDB telemetry | Scheduling, breakdowns, workshops, tires |
| Billing | SQL Server | MongoDB audit events | Invoices, freight billing, GST |
| Notification | SQL Server | Kafka | Email, SMS, push notifications |
| Tender | SQL Server | Vector DB | Tender repository, bids, contracts, AI analysis |
| AI | MongoDB | Vector DB | Assistant, tender analysis, route optimization, predictions |

## Clean Architecture Layers

```text
ServiceName.Domain
ServiceName.Application
ServiceName.Infrastructure
ServiceName.Api
```

## Kafka Topics

| Topic | Producer | Typical Consumers |
| --- | --- | --- |
| trip-created | Trip Service | Notification, Tracking, AI |
| trip-started | Trip Service | Tracking, Notification |
| trip-completed | Trip Service | Billing, Notification, AI |
| vehicle-assigned | Trip Service | Fleet, Tracking |
| maintenance-created | Maintenance Service | Fleet, Notification, AI |
| invoice-generated | Billing Service | Notification, Finance integrations |
| notification-created | Any service | Notification Service |
