# Commodore PET Hat

A wire-frame hat in green on black, drawn point by point in the style of the old Commodore PET, with a caption on top.

**Level:** 201

The program is a conversion of a PET BASIC listing; the source comment links to the Facebook group post it came from.

## Run it

```
dotnet run
```

The hat is drawn once when the program starts and then stays on screen. There are no controls.

## What it shows

- Drawing a 3D-looking surface by stepping through depth rows and plotting each point with `Draw`
- Mapping a sine-based height function and a skewed projection onto screen coordinates
- Text with `DrawString`
- An optional hidden-line pass (switched off) that would erase below each point with `DrawLine`
