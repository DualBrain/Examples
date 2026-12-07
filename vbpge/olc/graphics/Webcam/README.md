# Webcam

Shows the live picture from a webcam in the pixel window, one pixel at a time.

**Level:** 201

The source carries no video link; it follows the webcam work in javidx9's image-processing videos (see also the 8-Bits Image Processing sample). Needs a webcam, and Windows only: it uses OpenCvSharp with the Windows runtime package. The source also keeps several helper routines from javidx9's console-based version (a gray, a hue-based and a color classifier that choose a console character and colors for a pixel); the program does not call them.

## Run it

```
dotnet run
```

The window is 320 by 240 pixels, scaled up 4 times, and shows the camera image mirrored left to right. There are no controls. Startup progress is written to the console window title.

## What it shows

- Opening the first camera with OpenCvSharp's `VideoCapture` and asking for a 640 by 480 frame
- Reading a frame into a `Mat`, resizing it to the screen size and flipping it
- Reading each pixel through a typed indexer (`Vec3b`) and swapping from OpenCV's blue-green-red order to red-green-blue
- Writing every pixel to the screen with `Draw` each frame
