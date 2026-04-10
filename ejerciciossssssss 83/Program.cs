Console.WriteLine("Ingrese nota: ");
int nota = int.Parse(Console.ReadLine());

if (nota >= 60)
{
    Console.WriteLine("Ingrese asistencia (%): ");
    int asistencia = int.Parse(Console.ReadLine());

    if (asistencia >= 75)
        Console.WriteLine("Aprueba");
    else
        Console.WriteLine("Reprueba por asistencia");
}
else
    Console.WriteLine("Reprobado");

