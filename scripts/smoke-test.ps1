param(
    [string]$ToolPath = "winscope"
)

$ErrorActionPreference = "Stop"
& $ToolPath --help
& $ToolPath doctor
& $ToolPath config show
