// The sound of the OpenSilver backend: Web Audio, which decodes a sound file (WAV, MP3, OGG and what the browser knows) and mixes
// whatever plays. OpenSilverAudio.vb calls these functions. A sound has the number the engine gave it.
globalThis.pgeOsAudio = (function () {
  let context = null
  const buffers = new Map()  // number -> the decoded sound
  const voices = new Map()   // number -> the sources that are playing it

  // A page may only start sound after the user has clicked or pressed a key, so the context is created, and woken up if it is
  // asleep, each time it is needed (that is a good moment: a sound is being played because of what the user did)
  function ensure() {
    if (!context) context = new (window.AudioContext || window.webkitAudioContext)()
    if (context.state === 'suspended') context.resume().catch(() => {})
    return context
  }

  return {
    // bytes: a whole sound file. Decoding takes a moment and happens in the background; a sound can be played once it is done.
    load(id, bytes) {
      // decodeAudioData takes the buffer it is given, so it gets a copy
      ensure().decodeAudioData(bytes.slice().buffer)
        .then(decoded => buffers.set(id, decoded))
        .catch(error => console.warn('Sound ' + id + ' could not be decoded', error))
    },
    play(id, loop, volume) {
      const decoded = buffers.get(id)
      if (!decoded) return
      const audio = ensure()
      const source = audio.createBufferSource()
      source.buffer = decoded
      source.loop = loop
      const gain = audio.createGain()
      gain.gain.value = volume
      source.connect(gain).connect(audio.destination)
      if (!voices.has(id)) voices.set(id, [])
      const playing = voices.get(id)
      playing.push(source)
      source.onended = () => { const i = playing.indexOf(source); if (i >= 0) playing.splice(i, 1) }
      source.start()
    },
    // The first one that is playing, as the engine says
    stop(id) {
      const playing = voices.get(id)
      if (playing && playing.length > 0) playing.shift().stop()
    },
    stopAll() {
      for (const playing of voices.values()) for (const source of playing) source.stop()
      voices.clear()
    }
  }
})()
