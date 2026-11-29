#!/usr/bin/env bash
# Mide las LOC de cada archivo .cs de src/ con tu propio contador y suma el total.
# Uso (desde la raíz del proyecto): bash herramientas/medir-loc.sh
set -u
total=0
while IFS= read -r archivo; do
    salida=$(dotnet run --project src -c Release -- "$archivo" 2>&1)
    loc=$(printf '%s\n' "$salida" | grep -E '^Total LOC = ' | sed -E 's/^Total LOC = ([0-9]+).*/\1/')
    if [ -z "$loc" ]; then
        echo "ERROR: no se pudo contar $archivo"
        printf '%s\n' "$salida"
        exit 1
    fi
    printf '%5s  %s\n' "$loc" "$archivo"
    total=$((total + loc))
done < <(find src -name '*.cs' -not -path '*/obj/*' -not -path '*/bin/*' | sort)
echo "-----"
printf '%5s  TOTAL (src)\n' "$total"
