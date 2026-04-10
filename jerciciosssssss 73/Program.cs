Console.WriteLine("Ingrese un numero: ");
int numero=int.Parse(Console.ReadLine());

if (numero<0)
{
    Console.WriteLine("Negativo");
}
if (numero < 12)
{
    Console.WriteLine("Peque");
}
else if (numero <= 100)
{
    Console.WriteLine("Mediano");
}
else
{
    Console.WriteLine("Grande");
}
