#!/usr/bin/env bash
# Local pre-PR check. Mirrors what CI runs.
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$ROOT"

echo "==> dotnet restore"
dotnet restore WebApi.sln

echo "==> dotnet format --verify-no-changes"
dotnet format WebApi.sln --verify-no-changes --severity warn

echo "==> dotnet build (Release)"
dotnet build WebApi.sln --configuration Release --no-restore

echo "==> dotnet test"
dotnet test WebApi.sln --configuration Release --no-build

echo "OK"
