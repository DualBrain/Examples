# Siren

A two-tone siren made with SOUND, which takes a frequency in hertz and a length in clock ticks.

**Level:** 101

## What it shows

- `SOUND frequency, ticks` plays one tone; a tick is about 1/18th of a second.
- A `FOR` loop repeats the two tones three times.

## Try it

- Sweep the pitch with a loop: `FOR f% = 300 TO 900 STEP 20: SOUND f%, 1: NEXT`.
- Change the 700 and 500 to other frequencies.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run SIREN.BAS
```
