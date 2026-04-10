Console.WriteLine("¿Hay cupo? (1=Si, 0=No): ");
int cupo = int.Parse(Console.ReadLine());

if (cupo == 1)
{
    Console.WriteLine("¿Entregó papelería? (1=Si, 0=No): ");
    int papeleria = int.Parse(Console.ReadLine());

    if (papeleria == 1)
        Console.WriteLine("Inscripción completa");
    else
        Console.WriteLine("Falta papelería");
}
else
    Console.WriteLine("Sin cupo");
