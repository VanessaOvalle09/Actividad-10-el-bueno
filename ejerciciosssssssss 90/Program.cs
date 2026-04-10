Console.WriteLine("¿Entregó tarea? (1=Si, 0=No): ");
int tarea = int.Parse(Console.ReadLine());

if (tarea == 1)
{
    Console.WriteLine("¿Está completa? (1=Si, 0=No): ");
    int completa = int.Parse(Console.ReadLine());

    if (completa == 1)
        Console.WriteLine("Revisar");
    else
        Console.WriteLine("Incompleta");
}
else
    Console.WriteLine("Pendiente");

