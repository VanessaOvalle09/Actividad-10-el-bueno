Console.WriteLine("¿Aprobó examen? (1=Si, 0=No): ");
int examen = int.Parse(Console.ReadLine());

if (examen == 1)
{
    Console.WriteLine("¿Aprobó proyecto? (1=Si, 0=No): ");
    int proyecto = int.Parse(Console.ReadLine());

    if (proyecto == 1)
        Console.WriteLine("Gana curso");
    else
        Console.WriteLine("Falta proyecto");
}
else
    Console.WriteLine("No gana");
