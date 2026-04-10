Console.WriteLine("Ingrese número: ");
int numero = int.Parse(Console.ReadLine());

if (numero > 0)
{
    if (numero % 2 == 0)
        Console.WriteLine("Par");
    else
        Console.WriteLine("Impar");
}
else
    Console.WriteLine("No es positivo");
