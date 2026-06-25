# API Standards

All public service APIs are RESTful and versioned under /api/v1.

## Required API Capabilities

- Swagger/OpenAPI documentation.
- JWT bearer security.
- Role-based authorization.
- Global exception handling.
- Request rate limiting.
- Correlation ID propagation.
- Health checks at /health/live and /health/ready.
- Structured logs with correlation IDs.

## Role Matrix

| Role | Access Intent |
| --- | --- |
| Super Admin | Full platform administration |
| Operations Manager | Operations, trips, dashboards, tenders |
| Fleet Manager | Vehicles, maintenance, insurance, permits |
| Driver | Assigned trips and driver profile |
| Customer | Shipment visibility, invoices, tenders |
| Finance | Billing, invoices, GST, reports |
