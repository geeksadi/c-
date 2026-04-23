; ============================================================
; Приклад асемблерного коду (x86 NASM), що імітує if/else
; ------------------------------------------------------------
; Логіка:
;   int x = 10;
;   int y = 20;
;   int result;
;
;   if (x > y) {
;       result = x - y;
;   } else if (x == y) {
;       result = 0;
;   } else {
;       result = y - x;
;   }
; ============================================================

section .data
    x      dd 10          ; int x = 10
    y      dd 20          ; int y = 20
    result dd 0           ; int result = 0

section .text
    global _start

_start:
    mov eax, [x]          ; eax = x
    mov ebx, [y]          ; ebx = y

    cmp eax, ebx          ; порівняти x та y (x - y)
    jg  greater           ; if (x > y) -> перейти на greater
    je  equal             ; if (x == y) -> перейти на equal
    jmp less              ; інакше -> перейти на less

greater:
    sub eax, ebx          ; eax = x - y
    mov [result], eax     ; result = x - y
    jmp done

equal:
    mov dword [result], 0 ; result = 0
    jmp done

less:
    mov eax, ebx          ; eax = y
    sub eax, [x]          ; eax = y - x
    mov [result], eax     ; result = y - x
    jmp done

done:
    ; result містить відповідь
    ; завершення програми
    mov eax, 1
    int 0x80
