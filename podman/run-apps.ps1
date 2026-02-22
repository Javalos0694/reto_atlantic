# Desde podman: .\run-apps.ps1  (requiere podman compose o plugin)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir

Set-Location $scriptDir

Write-Host "Construyendo y levantando todos los servicios con Podman Compose..."
Write-Host ""

$composeCmd = "podman compose"
$null = podman compose version 2>$null
if ($LASTEXITCODE -ne 0) {
    $composeCmd = "podman-compose"
    $null = Get-Command podman-compose -ErrorAction SilentlyContinue
    if (-not $?) {
        Write-Host "No se encontró 'podman compose' ni 'podman-compose'."
        Write-Host "Instala el plugin: https://github.com/containers/podman-compose"
        Write-Host "O construye y ejecuta manualmente (ver podman/README-PODMAN.md)"
        exit 1
    }
}

& $composeCmd up -d --build

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "Servicios levantados. Espera unos segundos a que SQL Server arranque."
    Write-Host "  API:        http://localhost:8080"
    Write-Host "  Swagger:    http://localhost:8080/swagger"
    Write-Host "  Frontend:   http://localhost:3000"
    Write-Host "  RabbitMQ:   http://localhost:15672 (guest/guest)"
    Write-Host ""
    Write-Host "Para ver logs: $composeCmd logs -f"
    Write-Host "Para parar:    $composeCmd down"
} else {
    Write-Host "Error al levantar. Prueba ejecutar desde la carpeta podman: $composeCmd up -d --build"
}
