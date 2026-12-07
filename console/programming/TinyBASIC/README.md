# Tiny BASIC

A small Tiny BASIC interpreter written in Visual Basic.

**Level:** 301

Type numbered lines to build a program and run it, with 26 integer variables (`A` to `Z`), `PRINT`, `INPUT`, `LET`,
`IF ... THEN`, `GOTO`, `REM` and `LIST`, plus `RUN`, `NEW`, `SAVE`, `LOAD`, `MEM`, `CLS` and `HELP`.
It tokenizes in one pass and executes in a second.

## Run it

```
dotnet run
```

Try it:

```
10 PRINT "HELLO"
20 LET A=5
30 PRINT A*2
40 END
RUN
```

## What it shows

- How an interpreter works: tokenizing a line, then evaluating it
- Expression evaluation with a math stack
- Programs stored as numbered lines, as in the first microcomputer BASICs
