# Security Policy

WinScope MCP is designed to avoid arbitrary shell access. Please report security issues privately through GitHub security advisories when available.

Security principles:

- no generic shell or arbitrary command runner
- no destructive Sysinternals tools in MVP
- no PsExec exposure
- read-only diagnostics by default
- local JSONL audit log for every diagnostic operation
- output redaction before AI-facing results

Dump capture, process control, service control, registry mutation, and remote execution are intentionally excluded from this release.
