# Index of examples

157 samples. Open a folder to read its README and run it with `dotnet run`.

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

## vbpge

### 3d

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Raytracing Tex](vbpge/3d/RaytracingTex) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A ray tracer that draws six reflective spheres over a checkered floor and a sky gradient, one pixel at a time. |

### backends

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Android Backend](vbpge/backends/BackendAndroid) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an Android app, using .NET for Android (the Android API itself) rather than a UI framework, so a game runs on a phone or tablet. |
| [Avalonia Backend](vbpge/backends/BackendAvalonia) | 301 | Windows, Linux, macOS | [Avalonia](https://www.nuget.org/packages/Avalonia), [Avalonia.Desktop](https://www.nuget.org/packages/Avalonia.Desktop), [Avalonia.Themes.Fluent](https://www.nuget.org/packages/Avalonia.Themes.Fluent), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary [Avalonia](https://www.nuget.org/packages/Avalonia) window, so a game runs on Windows, Linux or macOS through the Avalonia UI toolkit instead of the library's own window code. |
| [Browser Backend](vbpge/backends/BackendBrowser) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Runs the engine in a web page on .NET's WebAssembly runtime, with the window being a `<canvas>` and the frame drawn by the library's built-in browser backend. |
| [Direct3D 11 Backend](vbpge/backends/BackendD3d11) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs a Direct3D 11 renderer into the library's own Windows window, drawing each frame as a texture on one triangle. |
| [EGL Backend](vbpge/backends/BackendEgl) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws the engine's frame with OpenGL ES 2 through EGL, the graphics API of the Raspberry Pi, Android and embedded Linux. |
| [FNA Backend](vbpge/backends/BackendFna) | 301 | Windows, Linux, macOS | [FNA.NET](https://www.nuget.org/packages/FNA.NET), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into FNA, a free reimplementation of Microsoft's XNA Framework, so a game that already knows `Game`, `SpriteBatch` and `Keyboard` can host the engine's screen. |
| [Framebuffer Backend](vbpge/backends/BackendFramebuffer) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Runs the engine on the Linux console with no window system at all, showing the frame through DRM/KMS or the older `/dev/fb0` framebuffer. |
| [GDI Backend](vbpge/backends/BackendGdi) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs a plain Windows GDI renderer into the library's own Windows window, with no OpenGL and no graphics library of any kind. |
| [GLUT Backend](vbpge/backends/BackendGlut) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into GLUT, which owns the window, the input and the main loop, with the frame drawn by fixed-function OpenGL. |
| [Headless Backend](vbpge/backends/BackendHeadless) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A backend with no window and no display at all: it feeds a tiny game scripted key presses and prints the frame it drew as text. |
| [MonoGame Backend](vbpge/backends/BackendMonoGame) | 301 | Windows, Linux, macOS | [MonoGame.Framework.DesktopGL](https://www.nuget.org/packages/MonoGame.Framework.DesktopGL), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into MonoGame, a free implementation of Microsoft's XNA Framework, so a game that already knows `Game`, `SpriteBatch` and `Keyboard` can host the engine's screen. |
| [OpenGL 1.x Backend](vbpge/backends/BackendGl1x) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws each frame with the fixed-function OpenGL 1.x pipeline, the way olcPixelGameEngine does, on the library's own X11 window. |
| [OpenGL 3.3 Backend](vbpge/backends/BackendGl33) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws each frame with an OpenGL 3.3 core profile renderer (shaders and a vertex array) on the library's own Windows or X11 window. |
| [OpenSilver Backend](vbpge/backends/BackendOpenSilver) | 401 | Windows, Linux, macOS | [OpenSilver](https://www.nuget.org/packages/OpenSilver), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into [OpenSilver](https://www.nuget.org/packages/OpenSilver), which runs Silverlight and WPF style applications in a web browser on .NET's WebAssembly runtime, so the engine's screen becomes a piece of an OpenSilver page. |
| [OpenTK Backend](vbpge/backends/BackendOpenTK) | 301 | Windows, Linux, macOS | [OpenTK](https://www.nuget.org/packages/OpenTK), [Silk.NET.OpenAL.Soft.Native](https://www.nuget.org/packages/Silk.NET.OpenAL.Soft.Native), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into [OpenTK](https://www.nuget.org/packages/OpenTK), a .NET wrapper for GLFW and OpenGL, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about OpenTK. |
| [Raylib Backend](vbpge/backends/BackendRaylib) | 301 | Windows, Linux, macOS | [Raylib-cs](https://www.nuget.org/packages/Raylib-cs), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into Raylib, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about Raylib. |
| [SDL2 Backend](vbpge/backends/BackendSdl2) | 301 | Windows, Linux, macOS | [ppy.SDL2-CS](https://www.nuget.org/packages/ppy.SDL2-CS), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into SDL2, which creates the window, delivers the input and shows each frame, so the library itself knows nothing about SDL2. |
| [Silk.NET Backend](vbpge/backends/BackendSilk) | 301 | Windows, Linux, macOS | [Silk.NET.Input](https://www.nuget.org/packages/Silk.NET.Input), [Silk.NET.OpenGL](https://www.nuget.org/packages/Silk.NET.OpenGL), [Silk.NET.Windowing](https://www.nuget.org/packages/Silk.NET.Windowing), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into Silk.NET, which creates the window, delivers the input and gives access to OpenGL, so the library itself knows nothing about Silk.NET. |
| [Uno Platform Backend](vbpge/backends/BackendUno) | 301 | Windows, Linux, macOS | [SkiaSharp](https://www.nuget.org/packages/SkiaSharp), [SkiaSharp.NativeAssets.Linux](https://www.nuget.org/packages/SkiaSharp.NativeAssets.Linux), [SkiaSharp.NativeAssets.Win32](https://www.nuget.org/packages/SkiaSharp.NativeAssets.Win32), [Uno.WinUI](https://www.nuget.org/packages/Uno.WinUI), [Uno.WinUI.Graphics2DSK](https://www.nuget.org/packages/Uno.WinUI.Graphics2DSK), [Uno.WinUI.Runtime.Skia.Win32](https://www.nuget.org/packages/Uno.WinUI.Runtime.Skia.Win32), [Uno.WinUI.Runtime.Skia.X11](https://www.nuget.org/packages/Uno.WinUI.Runtime.Skia.X11), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary Uno Platform window, so a game runs on Windows or Linux through WinUI's API instead of the library's own window code. |
| [Wayland Backend](vbpge/backends/BackendWayland) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A native Wayland window written with only `libwayland-client`: an xdg-shell toplevel, frames copied into shared-memory buffers, and pointer and keyboard input. |
| [WinUI 3 Backend](vbpge/backends/BackendWinUI3) | 301 | Windows only | [Microsoft.Windows.SDK.BuildTools](https://www.nuget.org/packages/Microsoft.Windows.SDK.BuildTools), [Microsoft.WindowsAppSDK](https://www.nuget.org/packages/Microsoft.WindowsAppSDK), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary WinUI 3 window from the Windows App SDK, so a game runs through Windows' own UI framework instead of the library's window code. |
| [WPF Backend](vbpge/backends/BackendWpf) | 301 | Windows only | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Plugs the engine into an ordinary WPF window, so a game runs inside the Windows presentation framework instead of the library's own window code. |

### demos

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [BLoad](vbpge/demos/BLoad) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Loads old QuickBASIC and PC-game picture files saved with BSAVE (the EGA and CGA GET fragments, full-screen TDP pictures and font files) and shows one of them on a pixel screen. |
| [BSave](vbpge/demos/BSave) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Code for reading and writing QuickBASIC SCREEN 13 pictures in the BSAVE format, using a 256 color palette and a `Sprite`. |
| [Camera Demo](vbpge/demos/CameraDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A little hero walks about a world four times the size of the screen, while a 2D camera follows it in the mode you pick. |
| [Color Computer Screen](vbpge/demos/CoCo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A mock-up of the startup screen of a Tandy Color Computer running Disk Extended Color BASIC 2.1: the banner, the OK prompt and a cursor that cycles through the machine's colors. |
| [Console Demo](vbpge/demos/ConsoleDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A bouncing ball that you control from the engine's own in-window console. |
| [Decal Demo](vbpge/demos/DecalDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Decals and layers: a picture drawn as a shape that can be turned, scaled, warped, tinted and blended, over a background layer that sways. |
| [Geometry Demo](vbpge/demos/GeometryDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A circle that follows the mouse over four shapes, showing which shapes it overlaps, where outlines cross and where a ray bounces. |
| [GW-BASIC Screen](vbpge/demos/GwBasic) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A mock-up of the startup screen of GW-BASIC 3.23 in 80 by 25 text mode: the banner, the Ok prompt, the function key bar along the bottom and a blinking cursor. |
| [Hardware 3D Demo](vbpge/demos/Hardware3DDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Three textured cubes turn at different distances, drawn with a perspective projection, a depth buffer and face culling. |
| [Key Test](vbpge/demos/KeyTest) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An on-screen keyboard that lights each key while you hold it, shows the Caps Lock and Num Lock states, and lists the most recent key events. It is a quick way to see exactly what the engine reports for your keyboard. |
| [Layer List Demo](vbpge/demos/LayerListDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A layers panel like the one in an image editor: a list of colored layers with one selected, which you can reorder, add to and remove from. |
| [Mod Demo](vbpge/demos/ModDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A module player in the spirit of MOD4WIN, the Windows tracker player of the 1990s, with a WinAmp style playlist editor. |
| [MP3 Demo](vbpge/demos/Mp3Demo) | 301 | Windows, Linux, macOS | [NLayer](https://www.nuget.org/packages/NLayer), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An MP3 player that shows how to teach the sound engine a file format it does not have. |
| [Network Demo](vbpge/demos/NetworkDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small chat over the Network extension: a server and clients that pass messages over TCP. |
| [Orbit Camera Demo](vbpge/demos/OrbitCameraDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of textured cubes seen through an orbit camera or a first person camera, with the cube and the floor point under the mouse found by sending a ray through the screen. |
| [Pop-Up Menu Demo](vbpge/demos/PopUpMenuDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Game style pop-up menus: nested tables, a scrolling panel, a disabled item and items with ID numbers, drawn from a small sprite sheet. |
| [Quad Tree Demo](vbpge/demos/QuadTreeDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Thousands of small squares drift around the window while a quad tree answers the question "which of them are inside this rectangle?", timed against a plain loop over all of them. |
| [QuickGui Demo](vbpge/demos/QuickGuiDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Every control of the QuickGui extension in one window: labels, a button, a check box, a slider, a text box, a list box, image buttons and a file-open dialog. |
| [Ray Cast Demo](vbpge/demos/RayCastDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A first-person walk through a tile map, drawn by ray casting with the RayCastWorld extension, with barrels you can push around. |
| [SCREEN 2 Demo](vbpge/demos/Screen2) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A mock-up of a QBasic program screen in 80 by 25 text mode: a "Primality Test" display with counters that tick up and a selection box that moves between three options. |
| [Shader Demo](vbpge/demos/ShaderDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Pixel shaders with the Shade extension: a picture is run through an effect on the graphics card and the result is drawn next to the original. |
| [Sound Demo](vbpge/demos/SoundDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The Sound extension without any sound files: a small keyboard synth, samples built in memory, a looping hum and a filter, with a scope that draws what is playing. |
| [Splash Demo](vbpge/demos/SplashDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A splash screen shown before the program starts: the engine logo holds, shakes and bursts apart for about five seconds, then the program's own updates begin. |
| [Split Screen Demo](vbpge/demos/SplitScreenDemo) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Manual rendering: the program draws the frame itself, in pieces, to show two views of the same turning cube side by side, one from the front and one from the top. |
| [Sprite Test](vbpge/demos/SpriteTest) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A thousand small sprites jitter over a tiled background, a simple test of how fast the engine draws sprites with transparency. |
| [Transformed View Demo](vbpge/demos/TransformedViewDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A tile map you can pan and zoom, drawn in world units with a `TileTransformedView` so that decals, circles, a sprite and text all follow the view. |
| [Window Icon](vbpge/demos/WindowIcon) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Changes the program's window icon while it runs, using one call, `SetWindowIcon`, with a sprite drawn in code, a clock redrawn every second, or an image file. |
| [Window Mode Demo](vbpge/demos/WindowModeDemo) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The two window options of `Construct`, cohesion and a real window, so you can resize the window and see how each one behaves. |
| [Wireframe Demo](vbpge/demos/WireframeDemo) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Hierarchical wireframe models with the Wireframe extension: a gear on a base, a two-segment arm hanging off the gear's rim and a small hand at the arm's tip, where every child turns with its parent. |

### emulators

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [CHIP-8](vbpge/emulators/Chip8) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An interpreter for the CHIP-8 virtual machine: it loads a ROM into 4 KB of memory and runs it on a 64 by 32 pixel display. |

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Asteroids](vbpge/olc/games/Asteroids) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The classic arcade game: fly a wireframe ship, shoot the asteroids and watch them split into smaller ones. |
| [Breakout](vbpge/games/Breakout2) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A Breakout clone modeled on the Atari 2600 version: six rows of colored bricks, a four-section paddle that decides the rebound, a ball that speeds up as you play, and a score and lives counter drawn with hand-made digits. |
| [Breakout](vbpge/olc/games/Breakout) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A short Breakout game: a bat, a ball and a wall of blocks drawn from a text map of the level. |
| [Car Crime City 1](vbpge/olc/games/CarCrimeCity1) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The first part of a top-down city game in 3D: a city of buildings and roads you edit with the mouse, and a car you drive around it. |
| [Car Crime City 2](vbpge/olc/games/CarCrimeCity2) | 301 | Windows, Linux, macOS | [NLua](https://www.nuget.org/packages/NLua), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The second part of the top-down city game: a larger, multi-file version with an editable 3D city, loaded models and textures, and cars and pedestrians that drive and walk around on their own. |
| [Catrun](vbpge/games/Catrun) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small cat animation: a 32 by 13 pixel running cat, stored as a table of numbers, crosses the screen one frame at a time. |
| [Kimmie Fish](vbpge/games/KimmieFish) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Two fish, each built from short colored line segments, swim across the screen in opposite directions, changing color and height each time they wrap around. |
| [Minimaze](vbpge/games/Minimaze) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A first-person maze walker built on a raycaster: walls of different colors are drawn as vertical stripes, one for each column of the screen. |
| [Procedural Generation Universe](vbpge/olc/games/ProcGenUniverse) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A galaxy generated from nothing but coordinates: scroll through an endless field of stars and click one to see its planets and moons. |
| [Retro Arcade Racer](vbpge/olc/games/RetroArcadeRacer) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A pseudo-3D arcade racer in the style of OutRun: a road that bends into the distance, hills, striped curbs and lap times, all drawn with simple perspective math. |
| [Shadow of the Beast](vbpge/games/SotB) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A parallax scrolling demo in the style of the Amiga game Shadow of the Beast: layers of clouds, mountains, grass, trees and a fence scroll at different speeds while a runner and a bat animate, with the title music playing. |

### graphics

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [10 PRINT](vbpge/graphics/10print) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The classic one-line BASIC maze, `10 PRINT CHR$(205.5+RND(1));:GOTO 10`, drawn as random diagonal line segments that fill the screen and then scroll upward. |
| [1500 Circles](vbpge/graphics/1500_Circles) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A spirograph-like pattern built from 1,500 circles, added one per frame in a repeating cycle of colors. |
| [8 Bits Of Image Processing](vbpge/olc/graphics/8BitsImProc) | 301 | Windows only | [OpenCvSharp4.Windows](https://www.nuget.org/packages/OpenCvSharp4.Windows), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Eight classic image-processing algorithms running on live webcam video, drawn side by side with the input. |
| [Alpha Sparkles](vbpge/graphics/AlphaSparkles) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Hold the mouse button to spray translucent white and grey rays that build up into a glowing starburst. |
| [Amiga Ball](vbpge/graphics/AmigaBall) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A red and white checkered ball in the style of the famous Amiga demo, drawn pixel by pixel on a grey background with the colors cycling to make it look like it spins. |
| [Amiga Demo by Laxity](vbpge/graphics/AmigaDemoLaxity) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | An animated line curve in orange and cyan, drawn twice (normal and flipped) and slowly morphing as its parameters change. |
| [Animated Sinewave](vbpge/graphics/AnimWave) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of dots that forms a skewed three-dimensional surface and ripples like a wave. |
| [Archimedes Spiral](vbpge/graphics/ArchSpiral) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A single spiral drawn pixel by pixel from the polar equation of an Archimedean spiral. |
| [Art Circles](vbpge/graphics/ArtCircles) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A symmetrical arrangement of large overlapping circles on a colored background, drawn once with a custom pixel mode. |
| [Art Circles 2](vbpge/graphics/ArtCircles2) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Rings of overlapping circles whose count changes every few seconds, with overlapping areas flipped in color to create an interference pattern. |
| [Atlantis](vbpge/graphics/Atlantis) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flowing, swirling spiral line that wobbles like a wave, drawn translucently so the strands glow where they overlap. |
| [Bam Cymbal](vbpge/graphics/BamCymbal) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Circles of random size pulse out from the center in blue, drawn so fast that they pile up into a shimmering, cymbal-like disc. |
| [Banthorpe Plot](vbpge/graphics/BanthorpePlot) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A three-dimensional-looking surface plot with rippling terrain, redrawn as a parameter changes. |
| [Batoidea](vbpge/graphics/Batoidea) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flapping, ray-like shape made of vertical lines in a blue-to-yellow gradient, rippling like the wings of a manta ray. |
| [Boing Ball](vbpge/graphics/BoingBall) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The red and white checkered bouncing ball in the style of the Amiga demo, spinning above a purple grid with a grey shadow. |
| [Bouncing Balls 3](vbpge/graphics/Balls3) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Twenty green circles bounce around the window and reverse direction when they hit the edges. |
| [Boxes](vbpge/graphics/Boxes) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Rows of wireframe boxes in green, yellow and cyan, drawn with simple perspective and swaying from side to side. |
| [Bubble Universe](vbpge/graphics/BubbleUniverse) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A swirling cloud of dots drawn by iterating a pair of sine and cosine equations 40,000 times per frame, the "Bubble Universe" effect. |
| [Colorful Waves](vbpge/graphics/Waves) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A 3D chart of a rippling surface drawn as colored contour lines, in the style of QBasic's SCREEN 12. |
| [Commodore PET Hat](vbpge/graphics/CPET_Hat) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A wire-frame hat in green on black, drawn point by point in the style of the old Commodore PET, with a caption on top. |
| [Dotty Contours](vbpge/graphics/DottyContours) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of small dots whose positions and sizes are pushed around by a drifting noise field, so they flow like contour lines. |
| [Explode](vbpge/graphics/Explode) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A thousand dots burst out from the center of the screen and then fall under gravity. |
| [Fake Copper](vbpge/graphics/FakeCopper) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Horizontal shaded bars that wave up and down in front of a scrolling starfield, imitating the "copper bar" effect of the Amiga. |
| [Fake Voronoi Plasma](vbpge/graphics/FakeVoronoiPlasma) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A shifting, colorful plasma made of translucent squares, with a faint Voronoi-like look. |
| [Fedora](vbpge/graphics/Fedora) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A fedora hat that draws itself slowly, one point per frame, in yellow and grey. |
| [Fireworks](vbpge/graphics/Fireworks) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Rockets climb the screen, burst into fragments and then into fading stars, with gravity pulling everything down. |
| [Flippy Hex Maze](vbpge/graphics/FlippyHexMaze) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A hexagonal grid of three-armed cells whose arms rotate smoothly, so the maze appears to flip over and over. |
| [Flippy Hex Maze (Second Version)](vbpge/graphics/FlippyHexMaze2) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A second take on the flipping hex maze: each cell randomly turns a third of a turn and settles into a new orientation. |
| [Game of Life](vbpge/olc/graphics/GameOfLife) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Conway's Game of Life on a 160 by 100 grid, started from a random scatter of live cells. |
| [Gears](vbpge/graphics/Gears) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Seven colored gears of different sizes whose teeth ripple as they turn. |
| [Hyperspace](vbpge/graphics/Hyperspace) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flight through a tunnel of colored streaks rushing toward you, made by cycling the palette instead of redrawing. |
| [Isometric Tiles](vbpge/olc/graphics/IsometricTiles) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small isometric world: click a tile to cycle it through a visible tile, trees, a beach and water, with the tile under the mouse picked correctly. |
| [Loxodrome](vbpge/graphics/Loxodrome) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A spiral line wrapped around a sphere, seen in 3D, drawn in green. |
| [Mathematical Patterns](vbpge/graphics/AniMathPat) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Morphing scatter plots: a formula generates a cloud of 15,000 points, and the picture slides smoothly from one random pattern to the next. |
| [Mazes](vbpge/olc/graphics/Mazes) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A maze that builds itself on screen, one step at a time, using a depth-first search with a stack that backtracks when it gets stuck. |
| [Palette Boxes](vbpge/graphics/6502_Boxes) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A square outline made of four lines that sweeps inward, with each pass stepping the color of the pixels it crosses through a palette. |
| [Path Finding A*](vbpge/olc/graphics/PathFinding_AStar) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draw walls with the mouse and watch the A* algorithm find the shortest path between a start and an end node on a 16 by 16 grid. |
| [Path Finding Wave Propagation](vbpge/olc/graphics/PathFinding_WaveProp) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A flood-fill wave spreads out from a target on a grid, and the resulting distances are turned into a flow field of arrows that point the way around obstacles. |
| [Polygon Collisions 1](vbpge/olc/graphics/PolygonCollisions1) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Three convex polygons you can push around, with four different overlap tests you can switch between. |
| [Polygons](vbpge/graphics/4501_Polys) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A web of regular polygons, from triangles up to 19-sided shapes, drawn with every corner joined to every other corner. |
| [Random Area Filling](vbpge/graphics/AreaFill) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Randomly placed colored discs or squares that only land where there is empty space, so the screen slowly packs itself full. |
| [S Virjee Fractal](vbpge/graphics/SVirjeeFractal) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A zooming, shifting fractal rendered pixel by pixel, in blues, whites and the occasional hot color. |
| [Shadow Casting 2D](vbpge/olc/graphics/ShadowCasting2D) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Line of sight in 2D: a light follows the mouse in a room of blocks, and only the area the light can reach is lit. |
| [Shapes](vbpge/graphics/Shapes) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Random colorful polygons and stars pile up on the screen until it is cleared and the process starts again. |
| [Snow Balls](vbpge/graphics/SnowBalls) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A thousand snowflakes drift down a dark window, blown about by wind that changes direction every few seconds. |
| [Spiral](vbpge/graphics/Spiral) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Two thousand green dots form a looping, braided curve that slowly shifts, like a classic oscilloscope figure. |
| [Spirograph](vbpge/graphics/Spirograph) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A ring of short lines that turn around a circle, making a spirograph pattern in green. |
| [Spirographs](vbpge/olc/graphics/Spirographs) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Draws spirograph curves with a pen carried by a small gear rolling inside a large one, with sliders to change the gears. |
| [Sprite Transforms](vbpge/olc/graphics/SpriteTransforms) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A car sprite, rotated and positioned with a 2D affine transform and drawn with transparency. |
| [Webcam](vbpge/olc/graphics/Webcam) | 201 | Windows only | [OpenCvSharp4](https://www.nuget.org/packages/OpenCvSharp4), [OpenCvSharp4.runtime.win](https://www.nuget.org/packages/OpenCvSharp4.runtime.win), [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | Shows the live picture from a webcam in the pixel window, one pixel at a time. |
| [Xmas Tree](vbpge/graphics/XmasTree) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A rotating Christmas tree made of green dots, with a yellow star-like curve in front of it. |

### learning

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Empty](vbpge/olc/learning/Empty) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The smallest [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) program: a window with a blank pixel screen and the two methods every program overrides, ready to be filled in. |
| [Hello World](vbpge/olc/learning/HelloWorld) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A first tour of the pixel engine: random noise, colored squares, a square you move with the arrow keys, and a mouse cursor, switched with the space bar. |
| [Polymorphism](vbpge/olc/learning/Polymorphism) | 201 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A small drawing editor where lines, boxes, circles and curves are all handled through one abstract `Shape` class, with a pannable, zoomable grid. |

### math

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Lissajous Curves](vbpge/math/LissajousCurves) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A grid of twelve Lissajous curves, each drawn in a different QBasic color. |
| [Plinko](vbpge/math/Plinko) | 101 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | A Plinko board simulation: 5,000 dots stream across the screen, and at regular steps each one moves randomly up or down, so the crowd spreads out into a bell shape. |

### tools

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [NES Emulator Part 2: The CPU](vbpge/olc/tools/NESp2) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The 6502 processor at the heart of the NES, emulated in Visual Basic and shown in a debugger-style window that steps through a small hand-assembled program. |
| [NES Emulator Part 3: Buses, RAMs, ROMs and Mappers](vbpge/olc/tools/NESp3) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The NES emulator after it gets a system bus, cartridge loading and a first stub of the picture processor, which for now only draws random noise. |
| [NES Emulator Part 4: PPU Background Rendering](vbpge/olc/tools/NESp4) | 301 | Windows, Linux, macOS | [vbPixelGameEngine](https://www.nuget.org/packages/vbPixelGameEngine) | The NES emulator now draws backgrounds: the picture processor reads the pattern and name tables and the palettes, so a cartridge's screen appears, and the controller keys work. |

## winforms

### games

| Sample | Level | Runs on | Uses | About |
| --- | --- | --- | --- | --- |
| [Game Loop](winforms/games/GameLoop) | 301 | Windows only |  | A drawing benchmark in a Windows Forms game loop: each frame it clears a double-buffered surface, draws 1,400 random shapes and shows how many frames per second it managed. |
| [Typing Invaders](winforms/games/TypingInvaders) | 201 | Windows only |  | Letters fall down the window and you shoot them by pressing the matching key. |

---

*This file is generated from the samples by `ci-tools/Indexer`: do not edit it by hand.*
