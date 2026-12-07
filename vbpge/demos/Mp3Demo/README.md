# MP3 Demo

An MP3 player that shows how to teach the sound engine a file format it does not have.

**Level:** 301

`Mp3Decoder.vb` is an `IAudioDecoder` that wraps NLayer, a decoder written entirely in managed code. The library has no MP3 support of its own, so that no game carries a decoder it does not use. NLayer compiles into the program, so the result still publishes as one native AOT executable with no files beside it. No MP3 is included, and the program needs a sound device.

## Run it

```
dotnet run
```

Without arguments it looks for `.mp3` files next to the program and in the current folder; `dotnet run -- folder-or-file` names them instead. Left and Right choose the previous or next file, and Space plays the current file again from the start. The window shows the file name, the time, a level meter and a scope of the last 256 samples mixed.

There is also a Web folder that runs the same program in a browser: run dotnet run in it.

## What it shows

- Implementing `IAudioDecoder` and `IAudioSource` around a third party decoder
- Adding the format with one call, `Sound.AddDecoder`, after which `Sound.LoadMusic` plays MP3 like WAV
- `Sound.InitialiseAudio` with a queue size chosen for music, and `Sound.DestroyAudio` on exit
- `Sound.SetUserFilterFunction` to watch the mixed samples on the audio thread for the meter and scope
- Drawing the meter and the scope with `FillRect`, `DrawRect` and `DrawLine`
