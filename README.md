# Shutdown Timer

A small Windows app that shuts down the PC after a user-set countdown.

## Build & run

Requires the .NET 8 SDK on Windows.

```
dotnet run
```

Or to produce a single-file exe:

```
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true
```

The built `ShutdownTimer.exe` will be in `bin/Release/net8.0-windows/win-x64/publish/`.

## Usage

- Enter hours (0–23), minutes (0–59), seconds (0–59) — keyboard or up/down arrows.
- Click **Start** — the countdown begins and the button becomes **Cancel**.
- Editing any field while running re-targets the shutdown time immediately.
- At 00:00:00 the app runs `shutdown /s /f /t 0` (force) or `shutdown /s /t 0` (graceful) depending on the **Force shutdown** checkbox.

To abort an already-issued shutdown command, run `shutdown /a` in a terminal.
