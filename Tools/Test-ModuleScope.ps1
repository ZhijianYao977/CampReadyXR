[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [ValidateSet('I01','I02','I03','I04','I05')]
    [string] $Module,
    [string] $Base = 'origin/main'
)

$ErrorActionPreference = 'Stop'
$root = git -C $PSScriptRoot rev-parse --show-toplevel
if ($LASTEXITCODE -ne 0) { throw 'Run this script from a CampReady XR clone.' }
$directories = @{
    I01 = 'I01_ChooseTent'
    I02 = 'I02_Assembly'
    I03 = 'I03_Manipulation'
    I04 = 'I04_Environment'
    I05 = 'I05_SpaceBoundary'
}
$modulePath = "Assets/CampReadyXR/Modules/$($directories[$Module])"

function Get-Paths([string[]] $Arguments) {
    $paths = & git -C $root -c core.quotepath=false @Arguments
    if ($LASTEXITCODE -ne 0) { throw "Git could not enumerate changes: $($Arguments -join ' ')" }
    $paths
}

$paths = @(
    Get-Paths @('diff','--name-only','--no-renames',"$Base...HEAD",'--')
    Get-Paths @('diff','--cached','--name-only','--no-renames','--')
    Get-Paths @('diff','--name-only','--no-renames','--')
    Get-Paths @('ls-files','--others','--exclude-standard')
) | Sort-Object -Unique

$outside = @($paths | Where-Object {
    $_ -cne "$modulePath.meta" -and !$_.StartsWith("$modulePath/", [StringComparison]::Ordinal)
})
if ($outside.Count) {
    Write-Output "Files outside $modulePath (review required):"
    $outside | Write-Output
    exit 1
}
Write-Output "All changes are within $modulePath ($(@($paths).Count) files)."
