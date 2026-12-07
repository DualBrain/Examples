# 8 Bits Of Image Processing

Eight classic image-processing algorithms running on live webcam video, drawn side by side with the input.

**Level:** 301

Inspired by javidx9's [8-Bits Of Image Processing You Should Know!](https://youtu.be/mRM5Js3VLCk), which is written in C++. This is the same program in Visual Basic. Needs a webcam, and Windows only: it uses OpenCvSharp with its Windows package to capture the frames, opened through DirectShow.

## Run it

```
dotnet run
```

Keys 1 to 8 choose the algorithm: threshold, motion, low-pass, convolution, sobel, morphological, median and adaptive threshold. Z and X change the main setting of the chosen algorithm (the threshold, the time constant, the kernel, the bias), the morphological one also uses C to pick the operation and A and S to change the iteration count. Escape quits.

## What it shows

- Capturing frames with OpenCvSharp and turning them into a single-channel image of floating point values
- A small `Frame` class with pixel access and a copy method
- Thresholding, frame differencing for motion, a recursive low-pass filter and adaptive thresholding
- Convolution with blur, sharpen and sobel kernels, plus dilation, erosion, edge detection and a median filter
- Showing the input and result as images in the pixel window with text hints for the controls
