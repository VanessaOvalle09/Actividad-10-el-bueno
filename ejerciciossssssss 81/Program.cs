Console.WriteLine("¿Hay internet? (1=Si, 0=No): ");
int internet = int.Parse(Console.ReadLine());

if (internet == 1)
{
    Console.WriteLine("¿Señal buena? (1=Si, 0=No): ");
    int señal = int.Parse(Console.ReadLine());

    if (señal == 1)
        Console.WriteLine("Conexión estable");
    else
        Console.WriteLine("Conexión inestable");
}
else
    Console.WriteLine("Sin conexión"); 
