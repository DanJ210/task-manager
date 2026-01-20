# Task Manager

A simple task management dashboard using ASP.NET Core (.NET 10) and Vue 3 (Vite), with in-memory storage, CRUD endpoints, filtering, and a clean event-driven frontend.

## Prerequisites
- .NET SDK 10.0+
- Node.js 18+ (tested with v22) and npm

## Run (Dev)
Open two terminals:

1. API (HTTP on 5016):
```powershell
cd M:\source\task-manager\TaskManager.Api
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run
```

2. Frontend (Vite dev server on 5173):
```powershell
cd M:\source\task-manager\web
npm install
npm run dev
```

The frontend proxies `/api/*` to the API via `vite.config.js`.

## API Endpoints
- `GET /api/tasks/?status=&q=&dueFrom=&dueTo=&priority=`
- `GET /api/tasks/{id}`
- `POST /api/tasks/` { title, description?, dueDate?, priority }
- `PUT /api/tasks/{id}` { title?, description?, dueDate?, priority?, status? }
- `DELETE /api/tasks/{id}`

## Tests
Run unit tests for repository logic:
```powershell
cd M:\source\task-manager
dotnet test
```

## Notes
- CORS permits `http://localhost:5173` for local dev.
- HTTPS redirection is disabled in dev to simplify proxying.
