# Csorth

## Console arguments

- `-h`, `--help` - get help.
- `-i`, `--input` - input the path of the source code file.
- `-m`, `--mode` - choose the running modes. You can read the modes below.
---
- `sim` - simulation mode
- `com` - compilation mode
---

## The other tools users need to prepare

- GCC
- .NET FrameWork (now, maybe use native AOT soon)

## Built-in Words

### Oprations

- shr - logical shift right
- shl - loglcal shift left
- bor - bitwise or
- band - bitwise and
- swap - swap the top and the second one of the stack
```
pop a
pop b
push a
push b
```
- drop - delete the top of the stack:
```
add rsp, 8
```
- over - copy the second of the stack to the top
```
pop a
pop b
push b
push a
push a
```
- include - include other files to current file
```Csorth
// stdio.csorth
macro print
    1 write
end

// helloworld.csorth
include "stdio.csorth"
"Hello, world!\n" print
```

### Macros

Use `macro` to make other operations by built-in words.

```Csorth
macro print
    1 write
end

// use print
"Hello, world!\n" print
```

## Data Types

## Examples

### helloworld:

```csorth
"Hello, world\n!" 1 write
```

## Core

This program is made in C#. The core of the compilation part is C.

The core of this languadge is about a stack. All the operations (I mean now) cannot get away from `push` and `pop`.

## Compilation

The compilation part of the program depends on the GCC. By defualt, it's enable to use -O2.