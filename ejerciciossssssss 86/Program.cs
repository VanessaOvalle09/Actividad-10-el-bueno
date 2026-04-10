Console.WriteLine("¿Pago realizado? (1=Si, 0=No): ");
int pago = int.Parse(Console.ReadLine());

if (pago == 1)
{
    Console.WriteLine("¿Confirmado? (1=Si, 0=No): ");
    int confirmado = int.Parse(Console.ReadLine());

    if (confirmado == 1)
        Console.WriteLine("Factura emitida");
    else
        Console.WriteLine("Pago pendiente");
}
else
    Console.WriteLine("No pagado");
