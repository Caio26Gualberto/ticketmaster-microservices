# Ticketmaster Microservices

A simplified ticket booking platform built as microservices in **.NET 10**, used as a hands-on study of distributed systems patterns: **saga orchestration**, **transactional outbox**, **idempotent consumers** and **concurrent inventory reservation** without overselling.

> 🚧 **Work in progress.** The catalog and the per-ticket inventory model are done. Messaging and the saga are being built next. See [Roadmap](#roadmap).

## Architecture

| Service | Responsibility | Database |
|---|---|---|
| **EventService** | Events, ticket categories and the **ticket inventory** (single source of truth) | `events` (PostgreSQL) |
| **OrderService** | Orders and **saga orchestration**: drives the order through reservation, payment and confirmation | `orders` (PostgreSQL) |
| **PaymentService** | Simulated payment processing (approve / decline / refund) | `payments` (PostgreSQL) |
| **NotificationService** | Background worker that reacts to final order events | — |

The services talk only through **RabbitMQ**, and each one owns its database (*database per service*). There are no synchronous calls between services.

### Purchase flow (planned saga)

```mermaid
sequenceDiagram
    participant C as Client
    participant O as OrderService
    participant E as EventService
    participant P as PaymentService
    participant N as NotificationService

    C->>O: POST /orders
    O-->>C: 202 Accepted (orderId, Pending)
    O->>E: ReserveTickets
    E-->>O: TicketsReserved (ticketIds, unitPrice)
    O->>P: ProcessPayment
    P-->>O: PaymentApproved
    O->>E: ConfirmReservation (Reserved → Sold)
    O-)N: OrderConfirmed
```

**Compensations:**
- **Not enough tickets:** `ReservationFailed`, and the order becomes `Rejected`.
- **Payment declined:** `ReleaseTickets`, and the order becomes `Cancelled`.
- **Payment never arrives:** the reservation expires (`ExpiresAt`), the tickets go back to `Available`, and the order becomes `Cancelled`.

### Key design decisions

- **One row per ticket.** Every ticket has its own identity and lifecycle (`Available → Reserved → Sold`). This matches the real domain, where each ticket can be issued, checked in and refunded individually, and it spreads write contention across rows instead of a single hot counter row.
- **Reservation via `SELECT … FOR UPDATE SKIP LOCKED`.** Concurrent buyers lock *different* available rows instead of queueing on the same ones, backed by a partial index on available tickets.
- **The inventory lives in EventService.** OrderService never keeps a copy. It asks for a reservation through a message and receives the reserved ticket IDs and the price snapshot in the reply.
- **Orchestrated saga.** The `Order` entity *is* the saga state. EventService and PaymentService only react to commands and don't know the overall flow.
- **Idempotency by design.** Payments have a unique `OrderId`, and order/ticket state transitions are conditional updates, so redelivered messages are harmless.

## Tech stack

- .NET 10 / ASP.NET Core, EF Core 10 + Npgsql
- PostgreSQL 17 (one instance per service)
- RabbitMQ 4 (`RabbitMQ.Client`, no MassTransit, so that outbox and inbox are implemented by hand)
- Docker Compose
- k6 for load testing
- Scalar for API docs

## Conventions

- `Result<T>` in the application layer, with a uniform `ApiResponse<T>` envelope over HTTP: `{ isSuccess, code, message, data }`. The `code` values (e.g. `EVENT_NOT_FOUND`) are a stable contract for frontend i18n.
- Controllers → AppServices → repositories (generic repository plus specific repositories for conditional `ExecuteUpdate` operations).
- Imperative validation. No MediatR, AutoMapper or FluentValidation.

## Running locally

**Requirements:** .NET 10 SDK and Docker.

```bash
# infrastructure: 3x PostgreSQL + RabbitMQ
docker compose up -d

# run a service (migrations are applied on startup in Development)
dotnet run --project src/EventService
```

| Service | URL |
|---|---|
| EventService API docs | http://localhost:5101/scalar |
| RabbitMQ management | http://localhost:15672 (guest / guest) |

## Project structure

```
src/
├── BuildingBlocks/Ticketmaster.BuildingBlocks   # Result, ApiResponse, repository, service defaults
├── EventService                                 # catalog + ticket inventory
├── OrderService                                 # orders + saga orchestration
├── PaymentService                               # simulated payments
└── NotificationService                          # worker
tests/
└── k6                                           # load tests
```

## Roadmap

- [x] Infrastructure (Docker Compose, database per service)
- [x] EventService: events, categories, per-ticket inventory and availability
- [x] Domain entities for orders and payments
- [ ] Message contracts and RabbitMQ topology
- [ ] Concurrent reservation with `SKIP LOCKED`
- [ ] Transactional outbox and idempotent consumers (inbox)
- [ ] Orchestrated saga with compensations and reservation expiry
- [ ] PaymentService and NotificationService
- [ ] k6 load test proving zero overselling under high concurrency
