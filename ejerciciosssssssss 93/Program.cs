Console.WriteLine("¿Sistema encendido? (1=Si, 0=No): ");
int sistema = int.Parse(Console.ReadLine());

if (sistema == 1)
{
    Console.WriteLine("¿Está actualizado? (1=Si, 0=No): ");
    int actualizado = int.Parse(Console.ReadLine());

    if (actualizado == 1)
        Console.WriteLine("Listo");
    else
        Console.WriteLine("Actualizar");
}
else
    Console.WriteLine("Encender");

