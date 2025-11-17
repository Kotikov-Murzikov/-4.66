
Console.Write("Введите длину a1 меньшая: ");
double a1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину a2 средняя: ");
double a2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину a3 большая: ");
double a3 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину b1 меньшая: ");
double b1 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину b2 средняя: ");
double b2 = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите длину b3 большая: ");
double b3 = Convert.ToDouble(Console.ReadLine());

/*double x1;
x1 = a - 2;
double x2;
x2 = b - 2;*/

if (b1 <= a1 & b2 <= a2 & b3 <= a3)
{
    Console.WriteLine($"Кирпичь поместится.");
}
else
{
    Console.WriteLine($"Кирпичь не поместится.");
}