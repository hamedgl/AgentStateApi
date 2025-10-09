#!/bin/sh

# Run migrations
echo "Applying migrations..."
dotnet tool install --global dotnet-ef
dotnet ef database update --project AgentStateApi.csproj

# Start API
dotnet out/AgentStateApi.dll