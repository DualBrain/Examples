# QuickGui Demo

Every control of the QuickGui extension in one window: labels, a button, a check box, a slider, a text box, a list box, image buttons and a file-open dialog.

**Level:** 201

## Run it

```
dotnet run
```

Hover, click and drag the controls. The labels beside them report the current state: how many times the button was clicked, the slider's value, what you typed in the text box, the selected list item and the state of the image buttons. Click the text box to type and click anywhere else to finish. The "Open file dialog" button opens a file selector that takes over the window; press Backspace to go up a folder and Escape to close it. Escape does not quit the demo, so close the window to exit.

## What it shows

- A `Manager` that owns the controls, with its colors changed through `NormalColor`, `HoverColor` and `ClickColor`
- `Label`, `Button` (with its `Clicked` event), `CheckBox`, `Slider`, `TextBox` and `ListBox`
- `ImageButton` and `ImageCheckBox`, using small sprites made in code as their icons
- The `ModalDialog` file selector, updated at the start of `OnUserUpdate`
- The `Update` and `Draw` calls that run the controls each frame
