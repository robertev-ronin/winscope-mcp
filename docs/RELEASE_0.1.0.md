# WinScope MCP 0.1.0

Initial MVP release for safe local Windows diagnostics through typed Sysinternals wrappers and MCP.

## Included

- CLI command `winscope`
- MCP stdio server through `winscope mcp`
- MCP tools:
  - `find_file_lock_owner`
  - `check_file_signature`
  - `list_process_tcp_connections`
- Typed wrappers:
  - `handle.exe`
  - `sigcheck.exe`
  - `tcpvcon.exe`
- Sysinternals discovery through config, environment, PATH, and common folders
- local JSONL audit log
- secret redaction
- bounded timeout and output-size policy
- NuGet global tool package: `winscope-mcp`

## Release Assets

- `winscope-0.1.0-win-x64.zip`
- `winscope-0.1.0-win-x64.zip.sha256`
- `winscope-mcp.0.1.0.nupkg`
