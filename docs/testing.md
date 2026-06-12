# Testing

This repository uses a small console-based test harness to avoid external test package dependencies.

Run:

```powershell
dotnet run --project tests\ChuA.SampleApi.Tests\ChuA.SampleApi.Tests.csproj
```

The checks cover:

- Request validation
- Create/list/get behavior
- Complete behavior
- Repository and service wiring

This style keeps the sample easy to run in restricted environments while still demonstrating automated verification.
