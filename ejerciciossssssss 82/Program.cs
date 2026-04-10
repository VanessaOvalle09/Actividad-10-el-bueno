Console.WriteLine("¿Producto existe? (1=Si, 0=No): ");
int producto = int.Parse(Console.ReadLine());

if (producto == 1)
{
    Console.WriteLine("¿Hay stock? (1=Si, 0=No): ");
    int stock = int.Parse(Console.ReadLine());

    if (stock == 1)
        Console.WriteLine("Se puede vender");
    else
        Console.WriteLine("Agotado");
}
else
    Console.WriteLine("Producto no encontrado");
