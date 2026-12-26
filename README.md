# dotnet-cicd-pipeline

A small ASP.NET Core Web API with a complete CI pipeline: every push and pull
request to `main` restores, builds, runs the xUnit tests, and builds a Docker
image using GitHub Actions.

I built this while moving from application development into DevOps, to have one
clean example of the full path from code to a container image.

## Architecture

```
src/TaskApi/            ASP.NET Core minimal API (.NET 8)
tests/TaskApi.Tests/    xUnit tests (unit + integration via WebApplicationFactory)
Dockerfile              Multi-stage build (SDK image -> slim runtime image)
.github/workflows/      CI pipeline definition
```

The API keeps tasks in an in-memory store behind an `ITaskStore` interface, so
the storage can be swapped for EF Core later without touching the endpoints.

## Endpoints

| Method | Route                    | Description              |
|--------|--------------------------|--------------------------|
| GET    | `/health`                | Health check             |
| GET    | `/api/tasks`             | List all tasks           |
| GET    | `/api/tasks/{id}`        | Get one task             |
| POST   | `/api/tasks`             | Create a task            |
| PUT    | `/api/tasks/{id}/complete` | Mark a task completed  |
| DELETE | `/api/tasks/{id}`        | Delete a task            |

## Run locally

```bash
dotnet run --project src/TaskApi
# API listens on http://localhost:5000 by default
curl http://localhost:5000/health
```

Run the tests:

```bash
dotnet test tests/TaskApi.Tests
```

Run with Docker:

```bash
docker build -t taskapi .
docker run -p 8080:8080 taskapi
curl http://localhost:8080/health
```

## Pipeline stages

The GitHub Actions workflow (`.github/workflows/ci.yml`) runs on push and
pull requests to `main`:

1. **Checkout** the repository
2. **Set up .NET 8** SDK
3. **Restore** NuGet packages for the API and test projects
4. **Build** the API in Release configuration
5. **Test** with xUnit — the pipeline fails if any test fails
6. **Build Docker image** tagged with the commit SHA

## Next steps

- Push the image to a registry (GHCR) on merge to `main`
- Add a deploy job to a staging environment
- Swap the in-memory store for EF Core + SQL Server
