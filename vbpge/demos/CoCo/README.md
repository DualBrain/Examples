# Color Computer Screen

A mock-up of the startup screen of a Tandy Color Computer running Disk Extended Color BASIC 2.1: the banner, the OK prompt and a cursor that cycles through the machine's colors.

**Level:** 201

This is not an emulator: it does not run any BASIC or accept any input. It is the start of a simulator, and the source notes what is still to do (a screen buffer, scrolling, reading characters back from the screen). The colors are noted as matching the XRoar emulator in RGB mode.

## Run it

```
dotnet run
```

A 256 by 192 screen, scaled up four times, shows the green CoCo text screen with the banner and the OK prompt. The cursor block changes color about ten times a second. There are no controls.

The `run_coco.sh` script sets `LIBGL_ALWAYS_SOFTWARE=1` before running `dotnet run`, for systems that need software rendering.

## What it shows

- A table of the nine CoCo colors
- A CoCo-style `Cls` and `Print` written on top of the engine's `Draw`
- Drawing text from an 8 by 12 bitmap font in the `CharMap` class
- A blinking, color-cycling cursor driven by elapsed time
