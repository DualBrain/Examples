# Poetry

Writes random poetry in the style of Poe's The Raven, putting together stock phrases such as 'midnight dreary' and 'quoth the raven' with random commas, line breaks and indented lines. It pauses between verses until you press Return.

**Level:** 201

## What it shows
- `ON J GOTO` to pick the phrase group by position and `ON I GOTO` to pick one of five phrases within it (lines 90, 110, 120, 130, 240).
- `I=INT(INT(10*RND(1))/2)+1` to choose one of five phrases at random (line 215).
- `PRINT ...;` with a trailing semicolon to keep several phrases on one line (lines 100-135).
- `RND(1)>.19` and `RND(1)>.65` as chances for adding a comma or ending the line (lines 210-212).
- `INPUT "PRESS RETURN TO CONTINUE"` to pause between stanzas (line 237).

## What you might learn
- Generated text can come from a fixed grammar: each line has five slots, and each slot picks from a list.
- State variables `U`, `J` and `K` track where you are in a line, how many phrases have been printed and whether punctuation was added.
- Comparing a random value with a fraction is how to make something happen part of the time (about a 19 percent chance of a comma).
- The output looks different every run, though it comes from only a couple of dozen phrases.

## Try it
- Replace the phrases in lines 100-135 with your own words on another theme.
- Change `.19` and `.65` in lines 210 and 212 to see how punctuation and line length change.
- Change the test `K>20` in line 250 to change how long the poem runs before it restarts its pattern.

## Run it

In the browser, open **Examples** at [qbasic.com](https://qbasic.com) and choose it, or from a command line:

```
basic --dialect GWBASIC --run POETRY.BAS
```

## Where it comes from

From David Ahl's *BASIC Computer Games* (Creative Computing, 1978), which is in the public domain. The program is the version curated by Sam Moore at [classicbasicgames.org](http://www.classicbasicgames.org/); the book is online at [atariarchives.org](http://www.atariarchives.org/basicgames/).
