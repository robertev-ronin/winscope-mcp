# MCP Configuration

After installing the global tool:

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

The MCP server exposes:

- `find_file_lock_owner`
- `check_file_signature`
- `list_process_tcp_connections`

All three are read-only and call the same core services as the CLI.
