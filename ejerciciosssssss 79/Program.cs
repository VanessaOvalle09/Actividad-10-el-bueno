Console.WriteLine("¿Está inscrito? (1=Si, 0=No): ");
int inscrito = int.Parse(Console.ReadLine());

if (inscrito == 1)
{
    Console.WriteLine("¿Asistió? (1=Si, 0=No): ");
    int asistio = int.Parse(Console.ReadLine());

    if (asistio == 1)
        Console.WriteLine("Puede hacer examen");
    else
        Console.WriteLine("No puede");
}
else
    Console.WriteLine("No aparece");
