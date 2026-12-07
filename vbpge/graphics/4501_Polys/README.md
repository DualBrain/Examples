# Polygons

A web of regular polygons, from triangles up to 19-sided shapes, drawn with every corner joined to every other corner.

**Level:** 101

## Run it

```
dotnet run
```

The picture is drawn once when the program starts: green line work on a dark green background, in an 800 by 600 window. Press Escape to quit.

## What it shows

- Computing polygon corners with sine and cosine from an angle in degrees
- Nested loops that connect every pair of corners with `DrawLine`
- Drawing the whole image once in `OnUserCreate`
- Setting a background with `Clear`
