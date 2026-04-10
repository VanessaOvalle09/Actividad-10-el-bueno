Console.WriteLine("¿Hay señal? (1=Si, 0=No): ");
int señal2 = int.Parse(Console.ReadLine());

if (señal2 == 1)
{
    Console.WriteLine("¿Red correcta? (1=Si, 0=No): ");
    int red = int.Parse(Console.ReadLine());

    if (red == 1)
        Console.WriteLine("Conectado");
    else
        Console.WriteLine("Red incorrecta");
}
else
    Console.WriteLine("Sin señal");

