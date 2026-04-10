Console.WriteLine("¿Inició sesión? (1=Si, 0=No): ");
int sesion = int.Parse(Console.ReadLine());

if (sesion == 1)
{
    Console.WriteLine("¿Tiene permisos? (1=Si, 0=No): ");
    int permisos = int.Parse(Console.ReadLine());

    if (permisos == 1)
        Console.WriteLine("Mostrar menú");
    else
        Console.WriteLine("Sin permisos");
}
else
    Console.WriteLine("Debe iniciar sesión");

