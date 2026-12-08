# T-002 — Docker Compose skeleton

## Status
✅ Done

## Goal
Create a `docker-compose.yml` that brings up the supporting infrastructure for MiniOrder:
PostgreSQL (database), Redis (cache), and RabbitMQ (message broker). The API itself will be
added to the compose file in a later task (T-051) once its `Dockerfile` exists.

This task establishes the local development environment so that subsequent tasks
(EF Core, Redis, RabbitMQ) can be developed and tested against real services.

## Context
- The solution skeleton exists (`MiniOrder.slnx`, four projects under `src/`).
- No infrastructure services are running yet.
- `docker-compose.yml` currently exists but is empty.

## Prerequisites
- [x] Docker Desktop is installed and running on Windows.
- [x] T-001 (solution skeleton) is Done.

## Implementation steps
1. Write `docker-compose.yml` at the repository root with three services:
   - `postgres` (PostgreSQL 16, port 5432, volume for data persistence)
   - `redis` (Redis 7, port 6379)
   - `rabbitmq` (RabbitMQ 3-management, ports 5672 and 15672, management UI)
2. Define a named volume for PostgreSQL data.
3. Define a named network so all services can reach each other by name.
4. Add health checks for each service.
5. Document how to start/stop the stack in `README.md` (the "How to run" section already
   mentions `docker compose up --build`; extend it with a "Services" table).
6. Verify: `docker compose up -d` starts all three services, and:
   - `psql` (or any client) can connect to PostgreSQL on `localhost:5432`.
   - `redis-cli ping` returns `PONG` on `localhost:6379`.
   - RabbitMQ management UI is reachable at `http://localhost:15672` (guest/guest).

## Acceptance criteria
- [*] `docker compose up -d` starts three containers without errors.
- [*] `docker compose ps` shows all three as `healthy`.
- [*] PostgreSQL is reachable on `localhost:5432` with the configured credentials.
- [*] Redis responds to `PING` on `localhost:6379`.
- [*] RabbitMQ management UI is reachable at `http://localhost:15672`.
- [*] `docker compose down` stops and removes containers cleanly.
- [*] `README.md` documents the services and ports.

## Architectural decisions
- **Why PostgreSQL and not SQL Server?** PostgreSQL is open-source, runs well in Docker on
  any OS, and is explicitly listed in the project's tech stack. SQL Server would require
  accepting a license and a larger image.
- **Why named volumes?** So that `docker compose down` does not wipe data. Data is only
  removed with `docker compose down -v`.
- **Why a dedicated network?** So that services resolve each other by name (e.g., the API
  will connect to `postgres:5432`, not `localhost:5432` when running inside Docker).
- **Why health checks?** So that dependent services (added later) can wait for
  infrastructure to be ready via `depends_on: condition: service_healthy`.

## Outcome
- `docker-compose.yml` created with three services: PostgreSQL 16, Redis 7, RabbitMQ 3-management.
- Named volume `postgres_data` for persistence.
- Dedicated bridge network `miniorder-network`.
- Health checks configured for all three services.
- `README.md` updated with a "Services" table (ports and credentials).
- Verified: `docker compose up -d` starts all three containers as `healthy`.
- PostgreSQL 16.16 verified via `psql`.
- Redis verified via `PING` → `PONG`.
- RabbitMQ management UI verified at `http://localhost:15672`.