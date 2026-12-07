# Terminal UI

A small text-mode application with a menu bar, a window with controls, message boxes and a status bar, using the
Terminal.Gui library.

**Level:** 201

Type a name, tick a box, pick a color and press the button to see a message. The menu bar and status bar show how menus
and key shortcuts are set up. It uses Terminal.Gui 2.x, which runs in any terminal and supports the mouse.

## Run it

```
dotnet run
```

Use Tab to move between controls, F1 for the About box and Ctrl+Q to quit. The mouse works too.

## What it shows

- Creating the application with `Application.Create().Init()` and running a top-level window
- Layout with `X`, `Y`, `Pos` and `Dim` (written `[Dim]` in Visual Basic, since `Dim` is also a keyword)
- `MenuBar`, `StatusBar`, `TextField`, `CheckBox`, `OptionSelector` and `Button`
- Handling a button press with `AddHandler greet.Accepted`, and showing a `MessageBox`
