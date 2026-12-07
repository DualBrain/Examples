# GW-BASIC Screen

A mock-up of the startup screen of GW-BASIC 3.23 in 80 by 25 text mode: the banner, the Ok prompt, the function key bar along the bottom and a blinking cursor.

**Level:** 101

This is not an interpreter: it only draws the screen, and it takes no input.

## Run it

```
dotnet run
```

A 640 by 400 window shows grey text on black, with the function keys line (LIST, RUN, LOAD and so on) in inverse video on the last row. The cursor blinks about four times a second. There are no controls.

## What it shows

- Drawing text from an 8 by 16 bitmap font in the `CharMap` class
- Positioning text by row and column, as `LOCATE` does
- Swapping foreground and background colors for the inverse key labels
- A blinking cursor driven by elapsed time
