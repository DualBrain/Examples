# Key Test

An on-screen keyboard that lights each key while you hold it, shows the Caps Lock and Num Lock states, and lists the most recent key events. It is a quick way to see exactly what the engine reports for your keyboard.

**Level:** 201

## Run it

```
dotnet run
```

A window shows a keyboard drawn from rectangles. A key turns green while it is held and stays a lighter shade once it has been pressed. The lock lights below it follow the Caps Lock and Num Lock states, which stay on after you release the key, and the list at the bottom shows the newest events first, with a count of how often each key was pressed. Press Ctrl and Q together to quit (Escape is one of the keys being tested).

## What it shows

- `GetKey(...)` with its `Pressed`, `Held` and `Released` states for every key in the `Key` enumeration
- `CapsLock()` and `NumLock()`, the lock states, which are separate from the state of the key that toggles them
- Telling a key press (one event) from a key being held (many frames)
- Drawing a small interface from `FillRect`, `DrawRect`, `FillCircle` and `DrawString`
- Keeping a short event history in a list and a per-key count in a dictionary
