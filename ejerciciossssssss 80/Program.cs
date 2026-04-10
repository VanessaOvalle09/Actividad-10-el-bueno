Console.WriteLine("¿Archivo existe? (1=Si, 0=No): ");
int archivo = int.Parse(Console.ReadLine());

if (archivo == 1)
{
    Console.WriteLine("¿Se puede abrir? (1=Si, 0=No): ");
    int abrir = int.Parse(Console.ReadLine());

    if (abrir == 1)
        Console.WriteLine("Procesado");
    else
        Console.WriteLine("Error al abrir");
}
else
    Console.WriteLine("No encontrado");

