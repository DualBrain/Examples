// The canvas the engine's screen is drawn on. It sits behind OpenSilver's page (which is transparent), at the place the engine asks for.
// PixelScreen.vb calls these two functions.
globalThis.pgeOs = (function () {
  let canvas = null
  let context = null
  let image = null

  function ensure(width, height) {
    if (!canvas) {
      canvas = document.createElement('canvas')
      // pixelated: a small picture made big keeps its square pixels; pointer-events none: the page above it takes the mouse
      canvas.style.cssText = 'position: fixed; z-index: 0; image-rendering: pixelated; pointer-events: none;'
      document.body.insertBefore(canvas, document.body.firstChild)
    }
    if (canvas.width !== width || canvas.height !== height) {
      canvas.width = width
      canvas.height = height
      context = canvas.getContext('2d')
      image = null
    }
  }

  return {
    // bytes: width * height * 4 of R, G, B, A. x, y, w, h: where the picture goes, in the page's pixels.
    present(bytes, width, height, x, y, w, h) {
      ensure(width, height)
      canvas.style.display = 'block'
      canvas.style.left = x + 'px'
      canvas.style.top = y + 'px'
      canvas.style.width = w + 'px'
      canvas.style.height = h + 'px'
      const pixels = new Uint8ClampedArray(bytes.buffer, bytes.byteOffset, width * height * 4)
      context.putImageData(new ImageData(pixels, width, height), 0, 0)
    },
    clear() {
      if (canvas) canvas.style.display = 'none'
    }
  }
})()
