# Amiga Demo by Laxity

An animated line curve in orange and cyan, drawn twice (normal and flipped) and slowly morphing as its parameters change.

**Level:** 201

Based on a Commodore Amiga demo by Laxity, according to Richard Russell, who converted it to BBC BASIC (see the [video](https://www.facebook.com/100000571741711/videos/422067226929333/)). The source credits the SpecBAS port by ZXDunny for hints on converting it to Visual Basic.

## Run it

```
dotnet run
```

A 512 by 512 window shows two interlaced loops that twist and change shape over time. There are no controls.

## What it shows

- Computing 698 points per frame from sine and cosine formulas
- Joining the points into a closed shape with `DrawLine`
- Drawing the same point list a second time in reverse order and a different color
- Keeping animation state in `Static` variables and updating about 60 times a second
