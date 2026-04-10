Console.WriteLine("Ingrese saldo: ");
double saldo = double.Parse(Console.ReadLine());

if (saldo > 0)
{
    Console.WriteLine("Ingrese precio: ");
    double precio = double.Parse(Console.ReadLine());

    if (saldo >= precio)
        Console.WriteLine("Compra realizada");
    else
        Console.WriteLine("Saldo insuficiente");
}
else
    Console.WriteLine("Sin saldo");

