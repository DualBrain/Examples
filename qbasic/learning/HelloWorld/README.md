# Hello, World

The smallest complete QBasic program: clear the screen, print a line, ask for a name and greet the person.

**Level:** 101

## What it shows

- `CLS` clears the screen and `PRINT` writes a line (a bare `PRINT` writes an empty one).
- `INPUT` shows a prompt, waits for a line and stores it in a variable. A name ending in `$`, like `n$`, holds text.
- A `;` between the parts of a `PRINT` joins them with no extra space.

## Try it

- Change the greeting.
- Ask for an age too: `INPUT "How old are you"; age%` (a name ending in `%` holds a whole number), then print it.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --run HELLO.BAS
```
