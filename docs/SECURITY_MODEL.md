# Security Model

WinScope MCP sits between AI agents and Sysinternals. The core safety decision is that agents receive typed tools, not raw command execution.

## Allowed In MVP

- `handle.exe` for file-lock inspection
- `sigcheck.exe` for signature metadata
- `tcpvcon.exe` for TCP/UDP connection listing

## Excluded In MVP

- `psexec`
- `pskill`
- `movefile`
- `sdelete`
- `notmyfault`
- service control
- registry mutation
- remote execution
- process killing

## Controls

- `ProcessStartInfo.UseShellExecute = false`
- no `cmd.exe` or `powershell.exe` trampoline
- internally constructed arguments
- timeout and max-output limits from config
- secret redaction
- local audit logging
