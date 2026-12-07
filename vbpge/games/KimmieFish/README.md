# Kimmie Fish

Two fish, each built from short colored line segments, swim across the screen in opposite directions, changing color and height each time they wrap around.

**Level:** 101

## Run it

```
dotnet run
```

One fish swims from right to left and the other from left to right, with parts of each fish switching on and off to make it wiggle. Escape quits.

## What it shows

- Drawing a picture from many small rectangles with a `Line` helper that calls `FillRect`
- Using the 16 QBasic colors through `QBColor`
- Keeping animation state in `Static` variables
- Limiting updates to 60 per second with elapsed time
