# WASAPI

Reaches the Windows audio system through COM: finds the default sound device and activates its audio client.

**Level:** 301

Windows only: it uses the Windows Audio Session API (WASAPI) through COM.

## Run it

```
dotnet run
```

It prints each step and stops after the audio client has been activated and released. It does not play any sound.

## What it shows

- Declaring COM interfaces (`IMMDeviceEnumerator`, `IMMDevice`) with `ComImport` and `Guid` so Visual Basic can call them
- Asking for the default output device and activating `IAudioClient` through it
- Releasing a raw COM pointer with `Marshal.Release`
