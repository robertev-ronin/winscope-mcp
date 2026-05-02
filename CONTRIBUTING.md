# Contributing

Run the basic validation loop before submitting changes:

```powershell
dotnet restore WinScope.slnx
dotnet build WinScope.slnx
dotnet test WinScope.slnx
```

Keep wrappers typed and narrow. Do not add a generic command execution tool.
