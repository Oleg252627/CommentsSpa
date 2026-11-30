# Comments SPA

An educational single-page application for posting comments and threaded replies. The backend is built with .NET 10 and Entity Framework Core, the frontend uses Angular, and PostgreSQL is the primary database. The application and its infrastructure run with Docker Compose.

## Live demo

[Open Comments SPA](https://commentsspa-oleg.westeurope.cloudapp.azure.com/)

Comments SPA is deployed on an Azure virtual machine running Ubuntu
Server 24.04 LTS. Docker Compose runs the Angular frontend, the .NET
services, PostgreSQL, RabbitMQ, and Redis.

Caddy terminates HTTPS and forwards requests to the application gateway
at `127.0.0.1:5262`. The gateway routes requests to the frontend, the
GraphQL API, the attachment API, and the SignalR hub. PostgreSQL,
RabbitMQ Management, and Redis are accessible only from the VM.

## Features

- Create comments and replies with client-side and server-side validation for User Name, E-mail, Home page, CAPTCHA, and comment text.
- Allowlisted XHTML markup: `<a href="" title="">`, `<i>`, `<strong>`, and `<code>`. Other tags, unsafe URL schemes, and invalid tag nesting are rejected.
- Comment preview and formatting toolbar.
- Root comments displayed in a sortable table, with 25 items per page; default sort is LIFO. Sort by user name, email, or date.
- Nested replies with paginated loading.
- JPG, GIF, PNG, and TXT attachments. Images are proportionally resized to fit within 320×240 pixels, and text files are limited to 100 KB. Images can be viewed in a dialog.
- Root comment pages are cached in Redis for 30 seconds; the cache version is rotated after a new root comment is published. If Redis is unavailable, reads fall back to PostgreSQL and cache errors are logged. CAPTCHA challenges and attachment-processing statuses are also stored in Redis.
- RabbitMQ is used for attachment processing and comment events. New comments are delivered to clients through SignalR.
- GraphQL API for reading and publishing comments.

## Run with Docker Compose

You need Docker with Compose V2 and a running Docker Engine.

From the repository root, build and start the application:

```bash
docker compose up --build -d
```

Compose waits for PostgreSQL, RabbitMQ, and Redis to pass their health
checks before starting the dependent APIs. The APIs apply their EF Core
migrations on startup. Once the application is ready, open
[http://localhost:5262](http://localhost:5262).

| Service | URL |
|---|---|
| Application | [http://localhost:5262](http://localhost:5262) |
| GraphQL endpoint | [http://localhost:5262/graphql](http://localhost:5262/graphql) |
| RabbitMQ Management | [http://localhost:15672](http://localhost:15672) |

RabbitMQ Management uses the local development credentials
`comments` / `comments_dev`.

Check container status and follow logs:

```bash
docker compose ps
docker compose logs -f
```

Stop the stack and keep its data:

```bash
docker compose down
```

To reset the local environment, remove the Compose volumes. This deletes
the databases, queues, and pending uploads:

```bash
docker compose down -v
```

## Local development

The backend requires the .NET 10 SDK. The frontend requires Node.js 22 and npm.

```bash
dotnet restore CommentsSpa.sln
dotnet build CommentsSpa.sln
```

Start the frontend:

```bash
cd frontend
npm ci
npm start
```

The Angular development server runs at http://localhost:4200 and uses the proxy configured in `frontend/proxy.conf.json`. Start the backend APIs and infrastructure through Docker Compose before using the local frontend.

## Load testing

The `tests/load/` directory contains a k6 smoke test, a GraphQL read-load
scenario, and an SQL script that seeds one million comments
(900,000 root comments and 100,000 replies).

### Prepare the test database

Start the application in a dedicated Docker Compose project named
`commentsspa-load`. Follow the steps in
[Run with Docker Compose](#run-with-docker-compose), replacing `docker compose`
with `docker compose -p commentsspa-load` in each command. If the regular
stack is running on the same ports, stop it first.

Once the services have applied their migrations, seed the empty `comments`
database from the repository root:

```bash
docker compose -p commentsspa-load exec -T postgres \
  psql -v ON_ERROR_STOP=1 -U comments -d comments < tests/load/seed-comments.sql
```

### Run the tests

Install [k6](https://grafana.com/docs/k6/latest/set-up/install-k6/) and run
these commands from the repository root:

```bash
# Smoke test
k6 run tests/load/smoke.js

# Read-load test at 60 requests/s for two minutes
PRE_ALLOCATED_VUS=40 RATE=60 DURATION=2m k6 run tests/load/comments-load.js
```

The scenario covers the first page in LIFO order, sorting by user name and
email, page 30,000, and loading replies.

### Measured results

Two local Docker Compose runs with Redis caching enabled for root comments
passed all k6 thresholds. The repeat run completed 7,200 requests in two
minutes with zero dropped iterations and no HTTP or GraphQL failures.

| Operation | HTTP p95, first run | HTTP p95, repeat run |
|---|---:|---:|
| All requests | 5.53 ms | 5.23 ms |
| First page, LIFO | 5.31 ms | 5.02 ms |
| Sort by user name | 5.61 ms | 5.27 ms |
| Sort by email | 5.35 ms | 5.11 ms |
| Deep page (30,000) | 5.36 ms | 5.05 ms |
| Load replies | 6.26 ms | 6.02 ms |

These measurements reflect repeated GraphQL reads against the seeded dataset.
Publishing comments and processing attachments are outside the scope of
this scenario.

## Database schema

- `docs/database/CommentsSpa.mwb` — model for MySQL Workbench.
- `docs/database/CommentsSpa.workbench.sql` — SQL representation of the model for comparison. The application uses PostgreSQL; this SQL file is intended for viewing the schema in Workbench, not for creating the application's production database.
- EF Core migrations are in `src/Services/*/*/Persistence/Migrations/`.

## Repository structure

- `src/Services/Comments` — comments, CAPTCHA, GraphQL, and PostgreSQL integration.
- `src/Services/Attachments` — file uploads and background processing.
- `src/Services/CommentActivity` — SignalR notifications for new comments.
- `src/Gateway` — API gateway for the frontend and backend services.
- `frontend` — Angular SPA.
- `compose.yaml` — local environment and application services.
