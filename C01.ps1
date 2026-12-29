# Run in a fresh Windows PowerShell process from the project root.
$ErrorActionPreference = 'Stop'
Add-Type -Path (Join-Path $PSScriptRoot 'Assets/DiceScoring.cs')
$script:checks = 0

function Assert-Selection([string]$faces, [int]$expected, [int[]]$slots, [string]$rules) {
    [int[]]$roll = $faces.ToCharArray() | ForEach-Object { [int]::Parse($_) }
    $score = [Loaded.DiceScoring]::Evaluate($roll, $slots)
    $used = @($score.Groups | ForEach-Object { $_.Dice })
    $names = ($score.Groups | ForEach-Object { $_.Rule }) -join ','
    $wanted = if ($expected) { ($slots | Sort-Object) -join ',' } else { '' }
    if ($score.Points -ne $expected -or $score.Legal -ne [bool]$expected -or
        (($used | Sort-Object) -join ',') -ne $wanted -or ($rules -and $names -ne $rules) -or
        ($roll -join '') -ne $faces) {
        throw "$faces [$slots] expected $expected $rules, got $($score.Points) $names [$used]"
    }
    $script:checks++
}

function Assert-FullRoll([string]$faces, [int]$points, [string]$rules) {
    Assert-Selection $faces $points (0..($faces.Length - 1)) $rules
}

function Assert-BestSubset([int[]]$roll, [int]$expected) {
    $best = 0
    for ($mask = 1; $mask -lt (1 -shl $roll.Length); $mask++) {
        [int[]]$slots = 0..($roll.Length - 1) | Where-Object { $mask -band (1 -shl $_) }
        $best = [Math]::Max($best, [Loaded.DiceScoring]::Evaluate($roll, $slots).Points)
    }
    if ($best -ne $expected) { throw "$roll best was $best, expected $expected" }
    $script:checks++
}

Assert-FullRoll 1 100 Single
Assert-FullRoll 5 50 Single
Assert-FullRoll 2 0
Assert-FullRoll 16 0
Assert-FullRoll 54 0
Assert-FullRoll 111 1000 Triple
Assert-FullRoll 112 0
foreach ($face in 2..6) {
    Assert-FullRoll ([string]$face * 3) ($face * 100) Triple
    Assert-FullRoll (([string]$face * 2) + '1') $(if ($face -eq 5) { 200 } else { 0 })
}
Assert-FullRoll 2222 1000 'Four of a kind'
Assert-FullRoll 2223 0
Assert-FullRoll 22222 2000 'Five of a kind'
Assert-FullRoll 22223 0
Assert-FullRoll 222222 3000 'Six of a kind'
Assert-FullRoll 222223 0
Assert-FullRoll 112255 750 'Three pairs'
Assert-FullRoll 222244 0
Assert-FullRoll 222333 1500 'Two triplets'
Assert-FullRoll 222334 0
Assert-FullRoll 123456 1500 Straight
Assert-FullRoll 123455 0
Assert-FullRoll 1111 1100 'Triple,Single'
Assert-FullRoll 111666 1600 'Triple,Triple'
Assert-FullRoll 153336 0
Assert-Selection 153336 400 @(0,2,3,4) 'Single,Triple'
Assert-Selection 153336 450 @(0,1,2,3,4) 'Single,Single,Triple'
Assert-BestSubset @(1,5,3,3,3,6) 450
Assert-BestSubset @(2,2,3,3,4,6) 0
Assert-Selection 111 0 @(0,0,2)
Assert-Selection 111 0 @()
Assert-Selection 111 0 @(-1)
Assert-Selection 111 0 @(3)
Assert-Selection 111 100 @(2) Single
Write-Output "C01 PASS ($script:checks checks)"
