# Ejecutar: .\run-infra.ps1 (o desde raíz: .\podman\run-infra.ps1)
# Si sale "internal libpod error": podman pod rm -f reto-atlantic-infra; podman rm -f sqlserver rabbitmq redis 2>$null; .\run-infra.ps1

$ErrorActionPreference = "Stop"

$podName = "reto-atlantic-infra"
$sqlPassword = "reto2026!"

$null = podman pod exists $podName 2>$null
if ($LASTEXITCODE -ne 0) {
    podman pod create --name $podName -p 1433:1433 -p 5672:5672 -p 15672:15672 -p 6379:6379
} else {
    Write-Host "Pod '$podName' ya existe."
}

function Ensure-Container {
    param($Name, $ScriptBlock)
    $exists = podman ps -a --format "{{.Names}}" | Select-String -Pattern "^$Name$"
    if ($exists) {
        Write-Host "Contenedor '$Name' ya existe, iniciando..."
        podman start $Name
    } else {
        Invoke-Command -ScriptBlock $ScriptBlock
    }
}

Ensure-Container sqlserver {
    podman run -d --pod $podName --name sqlserver `
      -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=$sqlPassword `
      mcr.microsoft.com/mssql/server:2022-latest
}

Ensure-Container rabbitmq {
    podman run -d --pod $podName --name rabbitmq `
      rabbitmq:3-management
}

Ensure-Container redis {
    podman run -d --pod $podName --name redis `
      redis:7-alpine
}

Write-Host ""
Write-Host "Contenedores iniciados en pod $podName"
Write-Host "  SQL Server:    localhost:1433 (sa / $sqlPassword)"
Write-Host "  RabbitMQ:      localhost:5672 | UI: http://localhost:15672 (guest/guest)"
Write-Host "  Redis:         localhost:6379"
Write-Host ""
Write-Host "En Windows con Podman machine, si localhost no funciona usa: podman machine inspect --format '{{.ConnectionInfo.PodmanSocket.Host}}'"
