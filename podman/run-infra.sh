#!/usr/bin/env bash
set -e

POD_NAME="reto-atlantic-infra"
SQL_PASSWORD="reto2026!"

podman pod create --name "$POD_NAME" -p 1433:1433 -p 5672:5672 -p 15672:15672 -p 6379:6379 2>/dev/null || true

podman run -d --pod "$POD_NAME" --name sqlserver \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD="$SQL_PASSWORD" \
  mcr.microsoft.com/mssql/server:2022-latest

podman run -d --pod "$POD_NAME" --name rabbitmq \
  rabbitmq:3-management

podman run -d --pod "$POD_NAME" --name redis \
  redis:7-alpine

echo "Contenedores iniciados en pod $POD_NAME"
echo "  SQL Server:    localhost:1433 (sa / $SQL_PASSWORD)"
echo "  RabbitMQ:      localhost:5672 | UI: http://localhost:15672 (guest/guest)"
echo "  Redis:         localhost:6379"
