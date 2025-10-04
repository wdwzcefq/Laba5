Console.Write("Введите a: ");
int a = Convert.ToInt32(Console.ReadLine());
Console.Write("Введите b: ");
int b = Convert.ToInt32(Console.ReadLine());
Console.Write("Введите c: ");
int c = Convert.ToInt32(Console.ReadLine());
Console.Write("Введите d: ");
int d = Convert.ToInt32(Console.ReadLine());

int summa = 0;
if (a <= b && b <= c && c <= d)
{
    for(int i = b; i <= c; i++)
    {
        if(i % 2 != 0)
        {
            summa++;
        }
    }
    Console.WriteLine($"Количество нечетных чисел в диапазоне от {b} до {c} равно {summa}");
}
else {     Console.WriteLine("Ошибка: a должно быть меньше или равно b, b должно быть меньше или равно c, c должно быть меньше или равно d");
}