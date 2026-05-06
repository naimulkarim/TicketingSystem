# GitHub Repository Setup Guide

## 1. Create the repository on GitHub

Go to https://github.com/new and create a **new empty repository** named `TicketingSystem`.
Do NOT initialise it with a README (we push our own).

## 2. Push the code

```bash
# Make the script executable
chmod +x setup-github.sh

# Run with your GitHub username
./setup-github.sh <your-github-username>
```

If you prefer HTTPS with a Personal Access Token (PAT):
```bash
git remote add origin https://<PAT>@github.com/<username>/TicketingSystem.git
git push -u origin main
```

## 3. Add GitHub Actions Secrets

Go to **Settings → Secrets and variables → Actions → New repository secret**
and add the following:

| Secret name | Description | Example value |
|---|---|---|
| `SA_PASSWORD` | SQL Server SA password | `YourStr0ngPassw0rd!` |
| `RABBITMQ_USER` | RabbitMQ username | `ticketing` |
| `RABBITMQ_PASS` | RabbitMQ password | `ticketing_pass` |
| `REDIS_PASSWORD` | Redis password | `redis_pass` |
| `STRIPE_SECRET_KEY` | Stripe test secret key | `sk_test_xxx` |
| `JWT_SECRET` | JWT signing key | 32+ char random string |

## 4. Branch protection rules (recommended)

Go to **Settings → Branches → Add rule** for `main`:
- ✅ Require a pull request before merging
- ✅ Require status checks to pass (select: `dotnet`, `angular`, `docker`)
- ✅ Require branches to be up to date before merging
- ✅ Do not allow bypassing the above settings

## 5. Local development

```bash
# Copy and fill in env vars
cp .env.example .env

# Start full stack (SQL Server, RabbitMQ, Redis, all services, frontend)
docker compose up --build

# Services available at:
# Frontend        → http://localhost:4200
# API Gateway     → http://localhost:5000
# Identity        → http://localhost:5001
# Event Catalog   → http://localhost:5002
# Booking         → http://localhost:5003
# Payment         → http://localhost:5004
# Notification    → http://localhost:5005
# RabbitMQ UI     → http://localhost:15672
# Jaeger UI       → http://localhost:16686
```

## 6. EF Core migrations (first time)

Run these from the solution root after `docker compose up` starts SQL Server:

```bash
# Event Catalog
dotnet ef migrations add InitialCreate \
  --project src/Services/EventCatalog \
  --startup-project src/Services/EventCatalog

# Booking
dotnet ef migrations add InitialCreate \
  --project src/Services/Booking \
  --startup-project src/Services/Booking

# Payment
dotnet ef migrations add InitialCreate \
  --project src/Services/Payment \
  --startup-project src/Services/Payment
```

Migrations run automatically on service startup via `db.Database.MigrateAsync()`.

## 7. Running tests

```bash
# Unit tests
dotnet test tests/Unit/

# With coverage
dotnet test tests/Unit/ --collect:"XPlat Code Coverage"
```
