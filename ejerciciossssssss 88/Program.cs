Console.WriteLine("¿Cuenta existe? (1=Si, 0=No): ");
int cuenta = int.Parse(Console.ReadLine());

if (cuenta == 1)
{
    Console.WriteLine("¿Está activa? (1=Si, 0=No): ");
    int activa = int.Parse(Console.ReadLine());

    if (activa == 1)
        Console.WriteLine("Acceso permitido");
    else
        Console.WriteLine("Cuenta bloqueada");
}
else
    Console.WriteLine("No encontrada");

