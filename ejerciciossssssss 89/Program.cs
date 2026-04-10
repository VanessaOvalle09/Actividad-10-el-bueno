Console.WriteLine("¿Vehículo encendido? (1=Si, 0=No): ");
int vehiculo = int.Parse(Console.ReadLine());

if (vehiculo == 1)
{
    Console.WriteLine("¿Tiene gasolina? (1=Si, 0=No): ");
    int gasolina = int.Parse(Console.ReadLine());

    if (gasolina == 1)
        Console.WriteLine("Puede avanzar");
    else
        Console.WriteLine("Sin gasolina");
}
else
    Console.WriteLine("Apagado");

