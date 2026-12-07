# BLoad

Loads old QuickBASIC and PC-game picture files saved with BSAVE (the EGA and CGA GET fragments, full-screen TDP pictures and font files) and shows one of them on a pixel screen.

**Level:** 301

The files in the content folder come from the author's own PantherTek and Turing Degree games. The format notes are in the comments of `Loader.vb`.

## Run it

```
dotnet run
```

A 320 by 200 window shows the picture in `content/tsscene1.tdp`. There are no controls. To see another file, change the path in `Program.vb` (the other files in the content folder are listed there as comments).

## What it shows

- Reading a BLOAD header (the 0xFD magic byte and the segment, offset and length words) with a `BinaryReader`
- Telling the picture formats apart (TDP, GET fragments, single EGA plane, EGA font) and decoding the packed pixels
- Fixed EGA and CGA palettes held as tables
- Building a `Sprite` and filling it with `SetPixel`
- Drawing the sprite with `DrawSprite` in `OnUserUpdate`
