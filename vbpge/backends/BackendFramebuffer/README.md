# Framebuffer Backend

Runs the engine on the Linux console with no window system at all, showing the frame through DRM/KMS or the older `/dev/fb0` framebuffer.

**Level:** 301

**Runs on:** Linux

The whole screen is the window, and the keyboard and mouse come from the kernel's evdev devices. A game can run this way on a device with no desktop, such as a Raspberry Pi in console mode. The same renderer and input code serve both ways of reaching the screen.

## Run it

```
dotnet run
```

Run it from a Linux virtual console (not from inside a desktop session), as a user in the `video` and `input` groups. It uses DRM/KMS if `/dev/dri/card0` is available and otherwise `/dev/fb0`; `--drm` or `--fbdev` forces one, even on a desktop. The console is put in graphics mode with its keyboard off while the game runs and is restored on exit. Setting `VBPGE_FB_FILE=/path/frame.raw:640x400` draws into an ordinary file instead, for testing. When a desktop session is running (`DISPLAY` or `WAYLAND_DISPLAY` is set), or on another system, the library's default backend runs instead.

## What it shows

- A platform with no window: `DrmPlatform` finds the connected display and its preferred mode, creates and maps a dumb buffer and shows it with a mode set, using only ioctls (no libdrm)
- `FramebufferPlatform` doing the same through `/dev/fb0`
- Reading keyboard and mouse events from evdev devices and reporting them through `IEngineHost`
- Putting the console into graphics mode and restoring it on exit
- A renderer behind a small `IFramebuffer` interface that converts the frame to the device's 32 or 16 bit format and scales it with nearest neighbor
