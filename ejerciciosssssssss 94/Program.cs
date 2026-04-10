Console.WriteLine("Ingrese compra: ");
double compra = double.Parse(Console.ReadLine());

if (compra >= 200)
{
    Console.WriteLine("¿Tiene membresía? (1=Si, 0=No): ");
    int membresia = int.Parse(Console.ReadLine());

    if (membresia == 1)
        Console.WriteLine("Descuento mayor");
    else
        Console.WriteLine("Descuento básico");
}
else
    Console.WriteLine("Sin descuento");

