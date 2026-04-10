Console.WriteLine("Ingrese usuario: ");
string user = Console.ReadLine();

if (user == "admin")
{
    Console.WriteLine("Ingrese opción (1-2): ");
    int opcion = int.Parse(Console.ReadLine());

    if (opcion == 1)
        Console.WriteLine("Crear");
    else if (opcion == 2)
        Console.WriteLine("Eliminar");
}
else
    Console.WriteLine("No autorizado");