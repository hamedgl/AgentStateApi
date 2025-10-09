# AgentStateApi

AgentStateApi is a lightweight **.NET 8 Web API** that manages and tracks the state of call center agents.  
It receives real-time events such as `START_DO_NOT_DISTURB`, `CALL_STARTED`, or `CALL_ENDED`, and updates the agent’s current state in a **PostgreSQL** database using **Entity Framework Core**.

The project demonstrates clean API structure, dependency injection, and database integration using Docker Compose.

---

## Getting Started

### Prerequisites
Ensure you have the following installed:
- [Docker](https://www.docker.com/)
- [Docker Compose](https://docs.docker.com/compose/)

Create a `.env` file in the root directory with these variables:
```bash
POSTGRES_USER=postgres
POSTGRES_PASSWORD=Supostgres
POSTGRES_DB=agents
```

---

## Project Structure

```
AgentStateApi/
├── Controllers/        # API endpoints (AgentController)
├── Models/             # Data models (Agent, AgentSkill, AgentEvent)
├── Services/           # Business logic (AgentStateService for state transitions)
├── Data/               # EF Core DbContext (AgentDbContext)
├── Exceptions/         # Custom exceptions (LateEventException)
├── Program.cs          # Application entry point, DI setup, routing
├── appsettings.json    # Configuration (DB connection string, logging)
├── AgentStateApi.csproj # project configuration file and manages dependencies
├── Dockerfile          # Docker build configuration for the API
└── compose.yml  # Compose file for API, Postgres, and Adminer
```

###  Key Components

- **AgentController** → Handles HTTP requests for creating events and checking agent states.
- **AgentStateService** → Contains logic for computing next agent state based on received events.
- **AgentDbContext** → Manages database operations using Entity Framework Core.
- **Agent / AgentSkill** → Data models representing agents and their queue relationships.
- **LateEventException** → Handles invalid or out-of-sequence agent events gracefully.

---

## Running the Application

Start the entire stack (API + Postgres + Adminer + migrations) using:

```bash
docker compose up --build
```

Once running:
- **API** → [http://localhost:5000](http://localhost:5000)
- **Adminer (DB UI)** → [http://localhost:8080](http://localhost:8080)
- Migrations will be **applied automatically** at container startup.

---

## API Endpoints

### `POST /api/agent/event`
Submit an agent event that updates their state in the database.

**Example Request:**
```json
{
  "agentId": "6B29FC40-CA47-1067-B31D-00DD010662DA",
  "agentName": "John Smith",
  "timestampUtc": "2025-04-23T18:25:43.511Z",
  "action": "CALL_STARTED",
  "queueIds": [
    "3a8cc33a-3f09-4ce5-9c53-e94585a410c8",
    "3d887de3-8351-4391-b155-e174f472456a"
  ]
}
```

**Example Response:**
```json
{
  "id": "6B29FC40-CA47-1067-B31D-00DD010662DA",
  "state": "ON_CALL"
}
```

---

### `POST /api/agent/state`
Check the current state and assigned queues for a specific agent.

**Example Request:**
```json
{ "agentId": "6B29FC40-CA47-1067-B31D-00DD010662DA" }
```

**Example Response:**
```json
{
  "id": "6B29FC40-CA47-1067-B31D-00DD010662DA",
  "name": "John Smith",
  "state": "DO_NOT_DISTURB",
  "queueIds": ["3a8cc33a-3f09-4ce5-9c53-e94585a410c8"]
}
```

---

## Database and Migrations

The project uses **Entity Framework Core** (EF Core) for database access.

When running locally (without Docker), you can manually apply migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

When using Docker Compose, the migrations are automatically applied during container startup.

---

## Cleanup

To stop and remove all containers and volumes:
```bash
docker compose down -v
```

---

## Notes

This project was initialized using:
```bash
dotnet new webapi -n AgentStateApi
```
