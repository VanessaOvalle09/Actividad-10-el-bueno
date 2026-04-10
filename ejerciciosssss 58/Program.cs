Console.WriteLine("Ingrese su nota: ");
int nota=int.Parse(Console.ReadLine());

if (nota == 100)
{
    Console.WriteLine("Perfecto");
}
else if (nota >= 200)
{
    Console.WriteLine("Bien");
}
else
{
    Console.WriteLine("Debe mejorar");
}
