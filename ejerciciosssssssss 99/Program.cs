Console.WriteLine("Ingrese número: ");
int num2 = int.Parse(Console.ReadLine());

if (num2 < 0)
{
    if (num2 < -100)
        Console.WriteLine("Muy negativo");
    else
        Console.WriteLine("Negativo");
}
else
    Console.WriteLine("No negativo");
