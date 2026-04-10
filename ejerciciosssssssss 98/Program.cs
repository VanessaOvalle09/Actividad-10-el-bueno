Console.WriteLine("¿Alumno presente? (1=Si, 0=No): ");
int presente = int.Parse(Console.ReadLine());

if (presente == 1)
{
    Console.WriteLine("¿Llegó tarde? (1=Si, 0=No): ");
    int tarde = int.Parse(Console.ReadLine());

    if (tarde == 1)
        Console.WriteLine("Presente (tarde)");
    else
        Console.WriteLine("Presente");
}
else
    Console.WriteLine("Ausente");
