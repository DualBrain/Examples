# NES Emulator Part 2: The CPU

The 6502 processor at the heart of the NES, emulated in Visual Basic and shown in a debugger-style window that steps through a small hand-assembled program.

**Level:** 301

Inspired by javidx9's [NES Emulator Part #2: The CPU (6502 Implementation)](https://youtu.be/8XmxKPJDGU0), which is written in C++. This is the same program in Visual Basic. This is only the CPU part of the series: there is no PPU, cartridge or graphics yet, just 64 KB of RAM on a simple bus.

## Run it

```
dotnet run
```

The window shows two pages of memory, the CPU registers and flags, and a disassembly with the current instruction highlighted. Press the space bar to run one instruction, R to reset, I to send an interrupt request and N to send a non-maskable interrupt. The program loaded at address $8000 multiplies 10 by 3 by repeated addition and stores the result at address $0002.

## What it shows

- A `Bus` class with 64 KB of RAM that the CPU reads and writes through
- The 6502 as a class with its registers, status flags, addressing modes and the instruction set in a lookup table
- Cycle counting, so one `Clock` call is one tick and `Complete` says when an instruction has finished
- Reset, IRQ and NMI handling
- A disassembler that turns the memory into assembly text for the display
