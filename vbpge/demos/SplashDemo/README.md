# Splash Demo

A splash screen shown before the program starts: the engine logo holds, shakes and bursts apart for about five seconds, then the program's own updates begin.

**Level:** 101

Adding the extension as a field of the program's engine class is all it takes; it hooks the frames itself.

## Run it

```
dotnet run
```

You see the splash with a progress indicator, then a dark window that reads "The program starts here." and counts the seconds since the splash ended. Escape quits.

## What it shows

- Creating a `SplashScreen` as a field of the engine class, with no other wiring
- Setting its `Title` and `ShowProgress` in `OnUserCreate`
- Using `SplashScreen.EngineWordmark` as the logo
- That `OnUserUpdate` is not called until the splash is done
