# NES Emulator Part 3: Buses, RAMs, ROMs and Mappers

The NES emulator after it gets a system bus, cartridge loading and a first stub of the picture processor, which for now only draws random noise.

**Level:** 301

Inspired by javidx9's NES Emulator Part #3: Buses, RAMs, ROMs & Mappers, which is written in C++. This is the same program in Visual Basic. (The source comment links to the Part 2 video, so this README gives no link.) It loads the test cartridge `nestest.nes` from the `assets` folder next to it.

## Run it

```
dotnet run
```

The left side shows the 256 by 240 screen at double size, filled with noise, because the picture processor does not render anything yet. The right side shows the CPU registers, flags and the disassembly. Press C to run one CPU instruction, F to run one whole frame, the space bar to start or stop running continuously and R to reset.

## What it shows

- A `Bus` that connects the CPU, the 2C02 picture processor, the work RAM and a cartridge, and clocks them together
- Reading an iNES cartridge file into program and character memory, with a `Mapper` base class and `Mapper000` for the simplest cartridges
- A `Pge2C02` class with the NES color palette, scanline and cycle counters and a frame-complete flag, with its register reads and writes still empty
- Running the CPU at a third of the picture processor's clock rate
- Stepping an instruction or a frame at a time, then running at about 60 frames per second
