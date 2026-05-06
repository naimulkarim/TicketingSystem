#!/usr/bin/env bash
# =============================================================================
# setup-github.sh — Initialise the repo and push to GitHub
# Usage: ./setup-github.sh <github-username> <repo-name>
# Example: ./setup-github.sh johndoe TicketingSystem
# =============================================================================
set -euo pipefail

GITHUB_USER="${1:-}"
REPO_NAME="${2:-TicketingSystem}"

if [[ -z "$GITHUB_USER" ]]; then
  echo "❌  Usage: $0 <github-username> [repo-name]"
  exit 1
fi

echo "🚀  Setting up TicketingSystem for GitHub user: $GITHUB_USER"

# ── 1. Initialise git ─────────────────────────────────────────────────────────
git init
git branch -M main

# ── 2. Stage everything ───────────────────────────────────────────────────────
git add .
git commit -m "chore: initial scaffold

- 5 microservices (Identity, EventCatalog, Booking, Payment, Notification)
- API Gateway (YARP)
- Angular 17 frontend (NgRx, standalone components)
- Shared kernel (DDD base classes, Result pattern, pipeline behaviours)
- Docker Compose full stack
- GitHub Actions CI pipeline
- SQL Server + RabbitMQ + Redis infrastructure
- MassTransit booking saga
- Outbox pattern for at-least-once delivery
- Unit tests (xunit + FluentAssertions + NSubstitute)"

# ── 3. Add remote & push ──────────────────────────────────────────────────────
echo ""
echo "📡  Adding GitHub remote..."
git remote add origin "https://github.com/${GITHUB_USER}/${REPO_NAME}.git"

echo ""
echo "⬆️   Pushing to GitHub..."
echo "    (You will be prompted for your GitHub credentials or PAT)"
git push -u origin main

echo ""
echo "✅  Done! Repository available at:"
echo "    https://github.com/${GITHUB_USER}/${REPO_NAME}"
echo ""
echo "Next steps:"
echo "  1. Add GitHub Secrets (Settings → Secrets → Actions):"
echo "     SA_PASSWORD, RABBITMQ_USER, RABBITMQ_PASS, REDIS_PASSWORD"
echo "     STRIPE_SECRET_KEY, JWT_SECRET"
echo "  2. Create a branch protection rule on 'main'"
echo "  3. Run locally: cp .env.example .env && docker compose up --build"
