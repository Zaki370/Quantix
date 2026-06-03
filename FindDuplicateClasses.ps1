# FindDuplicateClassProperties.ps1
$projectRoot = "C:\Code\Quantix"

$classes = @{}

Get-ChildItem -Path $projectRoot -Recurse -Filter "*.cs" |
    Where-Object { $_.FullName -notlike "*\Migrations\*" -and 
                   $_.FullName -notlike "*\obj\*" -and 
                   $_.FullName -notlike "*\bin\*" } |
    ForEach-Object {
        $content = Get-Content $_.FullName -Raw
        
        # Extrahiere Properties (einfache Regex)
        $propertyMatches = [regex]::Matches($content, 'public\s+\w+\s+(\w+)\s*\{\s*get;\s*set;\s*\}')
        if ($propertyMatches.Count -gt 0) {
            $props = $propertyMatches | ForEach-Object { $_.Groups[1].Value } | Sort-Object
            $signature = "$($props -join ',')"
            
            $key = "$($_.BaseName):$signature"
            if (-not $classes.ContainsKey($key)) {
                $classes[$key] = @()
            }
            $classes[$key] += $_.FullName
        }
    }

# Ausgabe: Klassen mit gleichen Properties
foreach ($key in $classes.Keys | Where-Object { $classes[$_].Count -gt 1 }) {
    Write-Host "`n=== GLEICHE PROPERTIES: $($key.Split(':')[0]) ===" -ForegroundColor Yellow
    foreach ($file in $classes[$key]) {
        Write-Host "  $file" -ForegroundColor Cyan
    }
}