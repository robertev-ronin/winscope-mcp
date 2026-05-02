# Release Process

Release `0.1.0` is the first MVP release.

```powershell
dotnet restore WinScope.slnx
dotnet build WinScope.slnx -c Release
dotnet test WinScope.slnx -c Release
dotnet publish src/WinScope.Cli -c Release -r win-x64 --self-contained false -o artifacts/winscope-0.1.0-win-x64
Compress-Archive artifacts/winscope-0.1.0-win-x64/* artifacts/winscope-0.1.0-win-x64.zip
dotnet pack src/WinScope.Cli -c Release -o artifacts/package
git tag v0.1.0
git push origin v0.1.0
```
