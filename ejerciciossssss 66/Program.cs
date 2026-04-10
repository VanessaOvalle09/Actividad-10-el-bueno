Console.WriteLine("Ingrese un numero: ");
double numero=double.Parse(Console.ReadLine());

if (numero % 10 == 0)
{
    Console.WriteLine("Multiplo de 10");
}
else if (numero % 5 == 0)
{
    Console.WriteLine("Multiplo de 5");
}
else
{
    Console.WriteLine("No");
}
