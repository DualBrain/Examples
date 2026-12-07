# NES Emulator Part 4: PPU Background Rendering

The NES emulator now draws backgrounds: the picture processor reads the pattern and name tables and the palettes, so a cartridge's screen appears, and the controller keys work.

**Level:** 301

Inspired by javidx9's [NES Emulator Part #4: PPU - Background Rendering](https://youtu.be/-THeUXqR3zY), which is written in C++. This is the same program in Visual Basic. It loads the test cartridge `nestest.nes` from the `assets` folder next to it; a second cartridge, `mario1.nes`, is in the same folder but the program does not load it.

## Run it

```
dotnet run
```

The emulated screen is on the left at double size. The right side shows the CPU state, the disassembly, the eight palettes with the selected one outlined, and the two pattern tables. Press C to step one instruction, F to step a frame, the space bar to run or stop and R to reset. P chooses the palette used to show the pattern tables. The emulated controller is on X and Z (the two buttons), A and S (select and start) and the arrow keys.

## What it shows

- The 2C02 picture processor as a state machine clocked scanline by scanline and cycle by cycle
- The "loopy" VRAM address registers and the shift registers that fetch and shift out background tiles
- Palette memory and a function that turns a palette and index into a screen color
- Showing the pattern tables as sprites, so you can see the tile graphics the cartridge holds
- Generating the NMI at the start of vertical blank
- Reading a controller as a byte of button bits on the bus
