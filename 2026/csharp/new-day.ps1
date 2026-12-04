<#
.SYNOPSIS
    Scaffolds a new day: stub solver, empty input files, and registration in Program.cs.

.DESCRIPTION
    The solver is generated from templates/DaySolver.cs.template. Edit that file to change
    the stub. Placeholders:
        {{NAMESPACE}}  namespace taken from Solvers/ISolver.cs
        {{DAY}}        day number, unpadded (3)
        {{DD}}         day number, zero-padded (03)

.EXAMPLE
    ./new-day.ps1          # next day after the highest existing DayNNSolver
.EXAMPLE
    ./new-day.ps1 -Day 7
#>
param(
    [ValidateRange(1, 25)]
    [int]$Day
)

$ErrorActionPreference = 'Stop'

$projectDir = Get-ChildItem -Path $PSScriptRoot -Directory -Filter 'AdventOfCode*' | Select-Object -First 1
if (-not $projectDir) { throw "No AdventOfCode* project folder found under $PSScriptRoot" }

$solversDir   = Join-Path $projectDir.FullName 'Solvers'
$inputDir     = Join-Path $projectDir.FullName 'InputFiles'
$programCs    = Join-Path $projectDir.FullName 'Program.cs'
$templatePath = Join-Path $PSScriptRoot 'templates/DaySolver.cs.template'

if (-not $Day) {
    $existing = Get-ChildItem $solversDir -Filter 'Day*Solver.cs' |
        ForEach-Object { if ($_.Name -match '^Day(\d+)Solver\.cs$') { [int]$Matches[1] } }
    $Day = ($existing | Measure-Object -Maximum).Maximum + 1
}

$dd         = '{0:D2}' -f $Day
$className  = "Day${dd}Solver"
$solverPath = Join-Path $solversDir "$className.cs"

if (Test-Path $solverPath) { throw "$solverPath already exists." }

# Reuse whatever namespace the project currently uses.
$iSolver = [IO.File]::ReadAllText((Join-Path $solversDir 'ISolver.cs'))
if ($iSolver -notmatch 'namespace\s+([\w.]+)') { throw 'Could not find namespace in ISolver.cs' }
$namespace = $Matches[1]

$utf8Bom = [Text.UTF8Encoding]::new($true)

# Solver from template (written as UTF-8 with BOM + CRLF, matching the existing files)
$solver = [IO.File]::ReadAllText($templatePath).
    Replace('{{NAMESPACE}}', $namespace).
    Replace('{{DAY}}', "$Day").
    Replace('{{DD}}', $dd)
$solver = $solver -replace '\r?\n', "`r`n"
[IO.File]::WriteAllText($solverPath, $solver, $utf8Bom)
Write-Host "Created  Solvers/$className.cs"

# Empty input files (never overwrite input you've already pasted in)
foreach ($name in "day${dd}input.txt", "day${dd}input_sample.txt") {
    $path = Join-Path $inputDir $name
    if (Test-Path $path) {
        Write-Host "Exists   InputFiles/$name (left as is)"
    } else {
        [IO.File]::WriteAllText($path, '')
        Write-Host "Created  InputFiles/$name"
    }
}

# Register in Program.cs, keeping the Solvers array in day order
# (ReportAllAverages labels days by array index).
$program = [IO.File]::ReadAllText($programCs)
$entry   = "new $className(),"
$placeholder = [regex]::Match($program, "new\s+NullSolver\(\s*`"Day $Day`"\s*\),")

if ($program -match "new\s+$className\s*\(") {
    Write-Host "Skipped  Program.cs ($className already registered)"
} elseif ($placeholder.Success) {
    $program = $program.Remove($placeholder.Index, $placeholder.Length).Insert($placeholder.Index, $entry)
    Write-Host "Updated  Program.cs (replaced NullSolver placeholder for Day $Day)"
} else {
    $nl = if ($program.Contains("`r`n")) { "`r`n" } else { "`n" }
    $entries = [regex]::Matches($program,
        '(?m)^([ \t]*)new\s+(?:Day(\d+)Solver\(\)|NullSolver\("Day (\d+)"\)),[ \t]*(?=\r?$)') |
        ForEach-Object { [pscustomobject]@{ Match = $_; Day = [int]("$($_.Groups[2].Value)$($_.Groups[3].Value)") } }
    $before = $entries | Where-Object Day -lt $Day | Select-Object -Last 1
    $after  = $entries | Where-Object Day -gt $Day | Select-Object -First 1

    if ($before) {
        $m = $before.Match
        $program = $program.Insert($m.Index + $m.Length, "$nl$($m.Groups[1].Value)$entry")
    } elseif ($after) {
        $m = $after.Match
        $program = $program.Insert($m.Index, "$($m.Groups[1].Value)$entry$nl")
    } else {
        $open = [regex]::Match($program, '(?m)new\s+ISolver\[\]\s*\r?\n([ \t]*)\{[ \t]*(?=\r?$)')
        if (-not $open.Success) { throw 'Could not find the Solvers array in Program.cs' }
        $program = $program.Insert($open.Index + $open.Length, "$nl$($open.Groups[1].Value)    $entry")
    }
    Write-Host "Updated  Program.cs (registered $className)"
}

[IO.File]::WriteAllText($programCs, $program, $utf8Bom)
