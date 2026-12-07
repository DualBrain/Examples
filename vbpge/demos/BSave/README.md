# BSave

Code for reading and writing QuickBASIC SCREEN 13 pictures in the BSAVE format, using a 256 color palette and a `Sprite`.

**Level:** 201

## Run it

```
dotnet run
```

The program draws a small picture of colored rings from the 256 color palette, saves it as a QuickBASIC BSAVE file in the temp folder, reads the file back with `BLoad` and shows both pictures side by side, the one drawn in code on the left and the loaded one on the right. Escape quits. The functions are also meant to be copied into your own program.

## What it shows

- `BLoad`, which checks the 0xFD magic byte and the sizes, then turns the byte array into a `Sprite` with `SetPixel`
- `BSave`, which writes the 7 byte header and the bitmap, with the width stored times 8 as QuickBASIC does
- A 256 entry palette of `Pixel` values and a nearest color search to turn any sprite into palette indexes
- Reading and writing the binary file with a `FileStream`
