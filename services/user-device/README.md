# User Device service

## Configuration

Set these values through environment variables or another secret provider; do
not commit credentials:

- `ConnectionStrings__DefaultConnection`: PostgreSQL connection string.
- `OtpHash__SecretKey`: Base64-encoded key containing at least 32 bytes.

The service currently has no OTP delivery provider. The default notifier fails
explicitly; register an `IDeviceOtpNotifier` implementation in the host before
using OTP creation. No device API routes are exposed until authentication and
user-identity mapping are configured.

## Build and schema migration

From the repository root:

```powershell
dotnet build services\user-device\user-device.sln
dotnet ef database update --project services\user-device\UserDevice.Infrastructure\UserDevice.Infrastructure.csproj --startup-project services\user-device\UserDevice.WebAPI\UserDevice.WebAPI.csproj
```

The schema alignment migration removes legacy OTP rows because the old schema
stored OTP codes in plain text, and derives new device fields from existing
records.
