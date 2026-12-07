# Sound Demo

The Sound extension without any sound files: a small keyboard synth, samples built in memory, a looping hum and a filter, with a scope that draws what is playing.

**Level:** 301

## Run it

```
dotnet run
```

Hold A S D F G H J K to play the notes C to C through a simple sine synth. Space plays a ping and L starts or stops a looping hum; both are waves generated in memory and loaded as samples. T switches a filter on or off, which softens everything that is playing, and X stops every sample. The scope at the bottom of the window shows the mixed sound as it reaches the filter. It needs a working sound device.

## What it shows

- Starting and stopping audio with `Sound.InitialiseAudio` and `Sound.DestroyAudio`
- Building a wave in code and loading it with `Sound.LoadAudioSample`, then `PlaySample` (once or looping), `StopSample` and `StopAll`
- A user synth function set with `Sound.SetUserSynthFunction`, which runs on the audio thread while the game thread only writes target values
- A user filter function set with `Sound.SetUserFilterFunction`, here a low-pass filter that also feeds the scope
- Reading keys with `GetKey` and drawing the waveform with the pixel drawing calls
