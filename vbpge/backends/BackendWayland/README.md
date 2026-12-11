# Wayland Backend

A native Wayland window written with only `libwayland-client`: an xdg-shell toplevel, frames copied into shared-memory buffers, and pointer and keyboard input.

**Level:** 301

**Runs on:** Linux

The xdg-shell protocol is described by hand in `WaylandProtocol.vb`. Because some compositors do not decorate windows, the backend draws its own title bar, border, resize zones and cursors.

## Run it

```
dotnet run
```

A window shows a spinning wheel of lines and a dot that follows the mouse. Linux only, and only when a Wayland compositor is running (`WAYLAND_DISPLAY` set) and `libwayland-client.so.0` can be loaded. On any other system, or a Linux desktop that is not running Wayland, the library's default backend runs instead.

## What it shows

- One class implementing `IPlatform`, `IRenderer`, `IWindowControl` and `IWindowIcon` directly on the Wayland client library, with no X11 and no OpenGL
- Describing the Wayland and xdg-shell protocol calls by hand with `DllImport`
- Showing a frame by copying it into a shared-memory buffer
- Drawing a title bar, border, resize zones and cursor images itself (`CursorImages.vb`)
- Turning Wayland pointer and keyboard events into engine input
