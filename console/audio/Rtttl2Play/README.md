# RTTTL to PLAY

Converts a ringtone in RTTTL format into a numbered BASIC program of `PLAY` statements.

**Level:** 201

It runs on any system.

## Run it

```
dotnet run -- input.txt output.bas
```

Give it a text file holding one RTTTL ringtone, such as `Simple:d=4,o=5,b=140:c,e,g,2c6,p,8a,8g`, and the name of the file to write. The output is a BASIC program with numbered `PLAY` lines.

## What it shows

- Parsing the RTTTL format: its name, defaults and note list
- Turning note lengths, dots and octaves into GW-BASIC `PLAY` commands
- A small file-to-file converter with its arguments checked
