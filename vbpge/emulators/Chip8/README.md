# CHIP-8

An interpreter for the CHIP-8 virtual machine: it loads a ROM into 4 KB of memory and runs it on a 64 by 32 pixel display.

**Level:** 301

## Run it

```
dotnet run
```

The program loads `1-chip8-logo.ch8` from the `tests` folder next to it, which is one of a set of CHIP-8 test ROMs. To run another one, change the `rom` line in `Program.vb` (the others are listed there as comments). The 16-key CHIP-8 keypad is on the left of the keyboard:

```
1 2 3 4        1 2 3 C
Q W E R   ->   4 5 6 D
A S D F        7 8 9 E
Z X C V        A 0 B F
```

The machine is stepped at about 720 instructions per second, its two timers count down, and the screen is drawn at 60 frames per second in gold on brown. The decoder also includes the scroll instructions and the high and low resolution switches of Super CHIP-8, but the window stays 64 by 32. Nothing in the source plays the beep.

## What it shows

- A fetch, decode and execute loop with a `Select Case` on the opcode nibbles
- Registers, the index register, the stack, the two timers and the built-in hexadecimal font
- Sprite drawing by XOR with collision reporting in `VF`
- Mapping a keyboard onto a hexadecimal keypad
- Running the emulator at a different rate from the display
