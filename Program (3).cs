// ============================================================
// C# код, що відповідає асемблерному коду з if/else
// ============================================================
//
// Асемблерний код виконував наступну логіку:
//
//   mov eax, [x]     ->  читає змінну x в регістр eax
//   mov ebx, [y]     ->  читає змінну y в регістр ebx
//   cmp eax, ebx     ->  порівнює x та y
//   jg  greater      ->  якщо x > y  — стрибок на мітку greater
//   je  equal        ->  якщо x == y — стрибок на мітку equal
//   jmp less         ->  інакше      — стрибок на мітку less
//
// Мітки greater / equal / less відповідають блокам if / else if / else
// ============================================================

namespace AsmIfElse;

class Program
{
    static void Main(string[] args)
    {
        // ── Змінні (відповідають секції .data в асемблері) ──────────────
        int x      = 10;   // mov eax, [x]
        int y      = 20;   // mov ebx, [y]
        int result = 0;    // result dd 0

        Console.WriteLine("=== Симуляція if/else з асемблерного коду ===");
        Console.WriteLine($"x = {x}");
        Console.WriteLine($"y = {y}");
        Console.WriteLine();

        // ── if/else — відповідає cmp + jg/je/jmp ───────────────────────
        //
        // ASM:  cmp eax, ebx
        //       jg  greater
        //       je  equal
        //       jmp less
        //
        if (x > y)                  // jg greater
        {
            // ASM: greater:
            //      sub eax, ebx    -> eax = x - y
            //      mov [result], eax
            result = x - y;
            Console.WriteLine($"Гілка: x > y  (greater)");
        }
        else if (x == y)            // je equal
        {
            // ASM: equal:
            //      mov dword [result], 0
            result = 0;
            Console.WriteLine($"Гілка: x == y  (equal)");
        }
        else                        // jmp less
        {
            // ASM: less:
            //      mov eax, ebx    -> eax = y
            //      sub eax, [x]   -> eax = y - x
            //      mov [result], eax
            result = y - x;
            Console.WriteLine($"Гілка: x < y  (less)");
        }

        // ASM: done:
        Console.WriteLine($"result = {result}");
        Console.WriteLine();

        // ── Демонстрація всіх трьох гілок ───────────────────────────────
        Console.WriteLine("=== Демонстрація всіх трьох гілок ===");
        RunComparison(15, 5);    // x > y -> greater
        RunComparison(7,  7);    // x == y -> equal
        RunComparison(3,  9);    // x < y -> less
    }

    // ── Метод що повністю відтворює асемблерну логіку ───────────────────
    static void RunComparison(int x, int y)
    {
        int result;

        // cmp eax, ebx  (порівняння x та y)
        if (x > y)                  // jg  greater
        {
            result = x - y;         // sub eax, ebx
        }
        else if (x == y)            // je  equal
        {
            result = 0;             // mov dword [result], 0
        }
        else                        // jmp less
        {
            result = y - x;         // sub eax, [x]  (eax = y-x)
        }
        // jmp done

        string branch = x > y ? "greater (x > y)"
                      : x == y ? "equal   (x == y)"
                      : "less    (x < y)";

        Console.WriteLine($"  x={x,3}, y={y,3}  ->  гілка: {branch,-20}  result = {result}");
    }
}
