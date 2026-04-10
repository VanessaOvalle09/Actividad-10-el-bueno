Console.WriteLine("Ingrese el precio: ");
double precio=double.Parse(Console.ReadLine());

if (precio > 500)
{
    Console.WriteLine("Muy caro");
}
else if (precio > 100)
{
    Console.WriteLine("Caro");
}
else
{
    Console.WriteLine("Economico");
}
