# Spirograph

A ring of short lines that turn around a circle, making a spirograph pattern in green.

**Level:** 101

The source keeps three older versions of the same program in comments: Tektronix 4051 BASIC by David Emmons, BBC BASIC by Richard Russell and SpecBAS by Paul Dunn. The SpecBAS conversion is the one that runs; a BBC BASIC conversion sits next to it, switched off.

## Run it

```
dotnet run
```

The pattern is drawn on a dark green background and stays on screen. There are no controls.

## What it shows

- Stepping an angle with `For ... Step` and drawing a line from each point on a circle
- Converting between degrees and radians
- Comparing two ways of writing the same BASIC program
- `DrawLine` and `Clear` with custom `Pixel` colors
