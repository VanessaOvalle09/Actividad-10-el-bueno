Console.WriteLine("Ingrese un monto: ");
int monto=int.Parse(Console.ReadLine());

if (monto >= 500)
{
    Console.WriteLine("Descuento Grande");
}
else if (monto >= 200)
{
    Console.WriteLine("Descuento peque");
}
else
{
    Console.WriteLine("Sin Descuento");
}
