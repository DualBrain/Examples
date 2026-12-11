# Shadow of the Beast

A parallax scrolling demo in the style of the Amiga game Shadow of the Beast: layers of clouds, mountains, grass, trees and a fence scroll at different speeds while a runner and a bat animate, with the title music playing.

**Level:** 201

The music is an Amiga module (the title theme of the original game) played through the engine's module decoder.

## Run it

```
dotnet run
```

There are no controls: the scene scrolls by itself. The pictures and the music are read from the `assets` folder next to the program. A system with no sound just stays quiet.

There is also a Web folder that runs the same game in a browser: run `dotnet run` in it.

There is also an Android folder that runs it on a phone or tablet (it needs the `android` workload and the Android SDK; see the BackendAndroid sample): with an emulator or a device connected, run `dotnet build -t:Run -f net10.0-android -p:AndroidSdkDirectory=<your Android SDK folder>` in it (the folder can be left out if the `ANDROID_HOME` environment variable names it). It is the same game code, with the Android backend, sound card and PNG decoder plugged in from the Activity.

## What it shows

- Parallax scrolling: each layer is a wrapped sprite that moves at its own speed
- Loading PNG sprites, and drawing them with the engine's mask pixel mode so transparency is honored
- Frame animation for the character and the bat
- A vertical gradient drawn line by line for the sky
- Looping module music through the engine's sound system
- Loading the pictures one per frame so a host page can show a progress bar
