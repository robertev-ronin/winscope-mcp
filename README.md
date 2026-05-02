<p align="center">
  <img src="docs/assets/winscope-mcp-logo.png" alt="WinScope MCP logo" width="220" />
</p>

# WinScope MCP

Safe Windows diagnostics for AI agents. Sysinternals power, MCP safety rails.

WinScope MCP is a local .NET tool that wraps selected Microsoft Sysinternals command-line utilities behind typed, read-only commands and a local MCP server. It is designed for AI agents that need diagnostics without receiving arbitrary shell access.

## MVP 0.1

- `winscope doctor`
- `winscope tools list|locate|verify`
- `winscope config init|show`
- `winscope diag file-lock <path>`
- `winscope diag signature <path>`
- `winscope diag tcp [name-or-pid]`
- `winscope report devbox`
- `winscope audit tail`
- `winscope mcp`
- MCP tools: `find_file_lock_owner`, `check_file_signature`, `list_process_tcp_connections`

## Safety Model

WinScope does not expose a generic `run_command` tool. The CLI and MCP server call typed wrappers that construct allowed Sysinternals arguments internally.

Defaults:

- read-only diagnostics
- local-only execution
- typed wrappers only
- no PsExec or destructive Sysinternals tools
- timeout and output-size limits
- JSONL audit log under `%LOCALAPPDATA%\WinScope\logs`
- secret redaction before returning diagnostic output

## Install

From NuGet after publication:

```powershell
dotnet tool install --global winscope-mcp
winscope --help
```

Local package test:

```powershell
dotnet pack src/WinScope.Cli -c Release -o artifacts/package
dotnet tool install --tool-path artifacts/tool winscope-mcp --add-source artifacts/package --version 0.1.0
artifacts/tool/winscope.exe --help
```

## Sysinternals Setup

Install Sysinternals yourself. WinScope does not redistribute Microsoft binaries.

Discovery order:

1. Config `SysinternalsPath`
2. `WINSCOPE_SYSINTERNALS_PATH`
3. `PATH`
4. `C:\Tools\Sysinternals`
5. `C:\Sysinternals`
6. `%LOCALAPPDATA%\Sysinternals`

Initialize config:

```powershell
winscope config init
winscope config show
```

## CLI Examples

```powershell
winscope doctor
winscope tools verify --format json
winscope diag file-lock C:\src\App\bin\Debug\App.dll --format json
winscope diag signature C:\Windows\System32\notepad.exe
winscope diag tcp dotnet --format table
winscope report devbox --format markdown --output .\winscope-report.md
```

## MCP

Run:

```powershell
winscope mcp
```

Example MCP client config:

```json
{
  "mcpServers": {
    "winscope": {
      "command": "winscope",
      "args": ["mcp"]
    }
  }
}
```

## Packaging

```powershell
dotnet publish src/WinScope.Cli -c Release -r win-x64 --self-contained false -o artifacts/winscope-0.1.0-win-x64
dotnet pack src/WinScope.Cli -c Release -o artifacts/package
```
