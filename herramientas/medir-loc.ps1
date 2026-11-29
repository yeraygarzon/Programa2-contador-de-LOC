# Mide las LOC de cada archivo .cs de src\ con tu propio contador y suma el total.
# Uso (desde la raíz del proyecto): powershell -File herramientas\medir-loc.ps1
$total = 0
$archivos = Get-ChildItem -Path src -Recurse -Filter *.cs |
    Where-Object { $_.FullName -notmatch '[\\/](obj|bin)[\\/]' } |
    Sort-Object FullName
foreach ($archivo in $archivos) {
    $ruta = Resolve-Path -Relative $archivo.FullName
    $salida = dotnet run --project src -c Release -- $ruta 2>&1
    $linea = $salida | Where-Object { $_ -match '^Total LOC = (\d+)' } | Select-Object -First 1
    if (-not $linea) {
        Write-Host "ERROR: no se pudo contar $ruta"
        $salida
        exit 1
    }
    $loc = [int]($linea -replace '^Total LOC = (\d+).*', '$1')
    '{0,5}  {1}' -f $loc, $ruta
    $total += $loc
}
'-----'
'{0,5}  TOTAL (src)' -f $total
