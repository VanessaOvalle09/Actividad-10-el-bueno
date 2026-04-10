Console.WriteLine("Ingrese un numero: ");
int numero=int.Parse(Console.ReadLine());

if (numero > 0)
{
    Console.WriteLine("Positivo");
}
else if (numero == 0)
{
    Console.WriteLine("Cero");
}
else
{
    Console.WriteLine("Negativo");
}
