Console.WriteLine("¿Está inscrito? (1=Si, 0=No): ");
int insc = int.Parse(Console.ReadLine());

if (insc == 1)
{
    Console.WriteLine("¿Pagó? (1=Si, 0=No): ");
    int pago2 = int.Parse(Console.ReadLine());

    if (pago2 == 1)
        Console.WriteLine("Habilitado");
    else
        Console.WriteLine("No habilitado");
}
else
    Console.WriteLine("No existe");
