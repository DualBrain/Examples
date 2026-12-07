# Index of examples

34 samples. Open a folder to read its README and run it with `dotnet run`.

Levels are numbered like courses: **101** beginner, **201** intermediate, **301** advanced, **401** is for the ones that make you ask why they are even in this list.

## console

### audio

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Continuous Tone](console/audio/ContinuousTone) | 201 | Windows only |  | Plays a steady 440 Hz tone through the Windows WaveOut API by keeping several buffers in flight, and lists the sound devices. |
| [Mod Extract](console/audio/ModExtract) | 201 | Windows, Linux, macOS |  | Pulls the instrument samples out of Amiga tracker (`.mod`) music files and saves each one as a WAV file. |
| [Play to WAV](console/audio/Play2Wav) | 301 | Windows, Linux, macOS |  | Turns GW-BASIC PLAY strings into a WAV file, with three voices, volume, tempo and a choice of waveform. |
| [RTTTL to PLAY](console/audio/Rtttl2Play) | 201 | Windows, Linux, macOS |  | Converts a ringtone in RTTTL format into a numbered BASIC program of `PLAY` statements. |
| [Synth1](console/olc/audio/Synth1) | 101 | Windows only |  | Plays a single sine wave at the pitch of the key you press, with no envelope and no polyphony. |
| [Synth2](console/olc/audio/Synth2) | 201 | Windows only |  | Adds a choice of waveforms (sine, square, triangle, two kinds of saw and noise) and an ADSR envelope, so a note swells and fades like an instrument. |
| [Synth3](console/olc/audio/Synth3) | 201 | Windows only |  | Turns the oscillators into instruments (a bell and a harmonica) and plays several notes at once. |
| [Synth4](console/olc/audio/Synth4) | 301 | Windows only |  | Adds drum instruments and a sequencer that loops a beat while you play, and reaches the sound card through the Windows WaveOut API. |
| [Thread Player](console/audio/ThreadPlayer) | 301 | Windows only |  | A BASIC-style SOUND command that plays tones in the background on a second thread. |
| [Thread Player Ring](console/audio/ThreadPlayerRing) | 301 | Windows only |  | The background SOUND player again, with a ring of buffers that the sound card hands back through a callback. |
| [Two Second Tone](console/audio/TwoSecondTone) | 201 | Windows only |  | Plays a 440 Hz tone for two seconds through the Windows WaveOut API. |
| [WASAPI](console/audio/Wasapi) | 301 | Windows only |  | Reaches the Windows audio system through COM: finds the default sound device and activates its audio client. |
| [Wave Out Buffered](console/audio/WaveOutBuffered) | 301 | Windows only |  | A one-octave keyboard played through WaveOut, with the sound generated a buffer at a time. |
| [Wave Out File](console/audio/WaveOutFile) | 301 | Windows only |  | Plays a WAV file through the Windows WaveOut API, reading the format from the file header. |

### classics

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Acey Ducey](console/classics/AceyDucey) | 101 | Windows, Linux, macOS |  | The card game Acey-Ducey from *BASIC Computer Games*. |
| [Amazing](console/classics/Amazing) | 201 | Windows, Linux, macOS |  | The maze generator AMAZING from *BASIC Computer Games*. |
| [Cube](console/classics/Cube) | 201 | Windows, Linux, macOS |  | The game CUBE from *BASIC Computer Games*. |

### dotnet

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [File System Watcher](console/dotnet/FileSystemWatcher) | 101 | Windows, Linux, macOS |  | Watches a folder and prints a line each time a text file in it is created, changed, renamed or deleted. |
| [Json101](console/dotnet/Json101) | 101 | Windows, Linux, macOS |  | Reads JSON from a web service and works with it: how many times each release of a GitHub project has been downloaded. |

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Cave Diver](console/olc/games/CaveDiver) | 301 | Windows only |  | A tiny game in which you fall down a winding cave and steer with the arrow keys to stay inside it. |
| [Snake](console/olc/games/Snake) | 201 | Windows only |  | The classic snake game, drawn in the console with a character buffer. |
| [Tetris](console/olc/games/Tetris) | 201 | Windows only |  | Tetris in the console, with the pieces and the playing field kept in plain arrays. |

### learning

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Hello, World](console/learning/HelloWorld) | 101 | Windows, Linux, macOS |  | The smallest complete Visual Basic program: print a line, ask for a name and greet the person. |

### programming

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Quick Sort, the short way](console/programming/QSortModern) | 201 | Windows, Linux, macOS |  | Quicksort in a handful of lines using LINQ, in the style of the two-line version in Haskell. |
| [Sort Test](console/programming/SortTest) | 101 | Windows, Linux, macOS |  | Two simple sorts, an exchange sort and a bubble sort, run on the same 1000 random numbers and timed. |
| [Tiny BASIC](console/programming/TinyBASIC) | 301 | Windows, Linux, macOS |  | A small Tiny BASIC interpreter written in Visual Basic. |

### scripting

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Embedding Lua](console/olc/scripting/EmbeddingLua) | 201 | Windows, Linux, macOS | [NLua](https://www.nuget.org/packages/NLua) | Runs a Lua script from a Visual Basic program: reads values the script sets, calls a Lua function and lets the script call back into Visual Basic. |

### tools

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Compare Folders](console/tools/CompareFolders) | 101 | Windows, Linux, macOS |  | Compares two folders, including everything inside them, and lists what only one of them has and which files differ in size. |

### tui

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Terminal UI](console/tui/Tui) | 201 | Windows, Linux, macOS | [Terminal.Gui](https://www.nuget.org/packages/Terminal.Gui) | A small text-mode application with a menu bar, a window with controls, message boxes and a status bar, using the [Terminal.Gui](https://www.nuget.org/packages/Terminal.Gui) library. |

## quickvb

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Gorilla](quickvb/games/Gorilla) | 201 | Windows, Linux, macOS | [QB.Compatibility](https://www.nuget.org/packages/QB.Compatibility), [QB.Compatibility.Sdl](https://www.nuget.org/packages/QB.Compatibility.Sdl) | Microsoft's QBasic Gorillas, a two-player game in which two gorillas on a city skyline throw exploding bananas at each other. |
| [Nibbles](quickvb/games/Nibbles) | 201 | Windows, Linux, macOS | [QB.Compatibility](https://www.nuget.org/packages/QB.Compatibility), [QB.Compatibility.Sdl](https://www.nuget.org/packages/QB.Compatibility.Sdl) | Microsoft's QBasic Nibbles, a snake game for one or two players, converted to Visual Basic. |

### tools

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [RemLine](quickvb/tools/RemLine) | 201 | Windows, Linux, macOS | [QB.Compatibility](https://www.nuget.org/packages/QB.Compatibility) | Microsoft's QBasic line-number removal utility, converted to Visual Basic. |

## winforms

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Game Loop](winforms/games/GameLoop) | 301 | Windows only |  | A drawing benchmark in a Windows Forms game loop: each frame it clears a double-buffered surface, draws 1,400 random shapes and shows how many frames per second it managed. |
| [Typing Invaders](winforms/games/TypingInvaders) | 201 | Windows only |  | Letters fall down the window and you shoot them by pressing the matching key. |

---

*This file is generated from the samples by `ci-tools/Indexer`: do not edit it by hand.*
