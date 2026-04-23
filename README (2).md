# Асемблер → C#: симуляція if/else

## Завдання

Написати C# код, який відповідає асемблерному коду що імітує поведінку `if/else`.

---

## Асемблерний код (x86 NASM)

```asm
section .data
    x      dd 10
    y      dd 20
    result dd 0

section .text
_start:
    mov eax, [x]      ; завантажити x
    mov ebx, [y]      ; завантажити y

    cmp eax, ebx      ; порівняти x та y
    jg  greater       ; if (x > y)
    je  equal         ; else if (x == y)
    jmp less          ; else

greater:
    sub eax, ebx
    mov [result], eax
    jmp done

equal:
    mov dword [result], 0
    jmp done

less:
    mov eax, ebx
    sub eax, [x]
    mov [result], eax
    jmp done

done:
```

---

## Відповідність ASM → C#

| Асемблер | C# |
|---|---|
| `mov eax, [x]` | `int eax = x;` |
| `mov ebx, [y]` | `int ebx = y;` |
| `cmp eax, ebx` | умова в `if` |
| `jg greater` | `if (x > y)` |
| `je equal` | `else if (x == y)` |
| `jmp less` | `else` |
| `sub eax, ebx` | `result = x - y` |
| `jmp done` | вихід з блоку `if` |
| мітка `done:` | кінець `if/else` |

---

## Результат виконання

```
=== Симуляція if/else з асемблерного коду ===
x = 10
y = 20

Гілка: x < y  (less)
result = 10

=== Демонстрація всіх трьох гілок ===
  x= 15, y=  5  ->  гілка: greater (x > y)    result = 10
  x=  7, y=  7  ->  гілка: equal   (x == y)   result = 0
  x=  3, y=  9  ->  гілка: less    (x < y)    result = 6
```

---

## Запуск

```bash
dotnet run
```
