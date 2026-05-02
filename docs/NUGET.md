# NuGet Global Tool

Package ID: `winscope-mcp`

Command:

```powershell
winscope
```

Pack:

```powershell
dotnet pack src/WinScope.Cli -c Release -o artifacts/package
```

Publish to NuGet.org:

```powershell
dotnet nuget push artifacts/package/winscope-mcp.0.1.0.nupkg --api-key <NUGET_API_KEY> --source https://api.nuget.org/v3/index.json
```

Install:

```powershell
dotnet tool install --global winscope-mcp --version 0.1.0
```
