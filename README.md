# Csorth

## Oprations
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

## Core
The core of this languadge is about a stack. All the operations (I mean now) cannot get away from `push` and `pop`.

## Compilation
At first, the compilation of the languadge is by Nasm Windows x64. But soon, unlike Tsoding, I think that it will be not able to run in other systems.

So, now I try to use C to do the work for compilations. You need gcc to make the compilation part be supported.