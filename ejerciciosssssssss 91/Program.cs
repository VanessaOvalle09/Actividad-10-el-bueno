Console.WriteLine("Ingrese número (1-10): ");
int n = int.Parse(Console.ReadLine());

if (n >= 1 && n <= 10)
{
    if (n % 2 == 0)
        Console.WriteLine("Rango y par");
    else
        Console.WriteLine("Rango e impar");
}
else
    Console.WriteLine("Fuera de rango");
