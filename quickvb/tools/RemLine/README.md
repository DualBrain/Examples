# RemLine

Microsoft's QBasic line-number removal utility, converted to Visual Basic.

**Level:** 201

The conversion keeps the original comments and structure with as little change as possible.

RemLine reads a BASIC program, removes the line numbers nothing refers to, and keeps the ones that are the target of
`GOTO`, `GOSUB`, `THEN`, `ELSE`, `RESUME`, `RESTORE`, `RUN` or `ERL`. It was one of the programs that shipped with
MS-DOS 5.0. It uses [QB.Compatibility](https://github.com/DualBrain/QB.Compatibility), the library that provides the
QBasic statements (`INPUT`, `LINE INPUT`, `OPEN`, `NAME`, ...) as Visual Basic methods.

## Run it

```
dotnet run
```

It asks for the input file and the output file. Give the same name for both and the original is kept as `.BAK`.

## What it shows

- A real QBasic program converted by hand, with the original comments and structure kept
- `OPEN`, `LINE INPUT`, `PRINT #` and `NAME` through QB.Compatibility
- `RawConversion.vb` is the same program converted statement by statement, for comparison with `Program.vb`
