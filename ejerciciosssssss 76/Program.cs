Console.WriteLine("Ingrese edad: ");
int edad = int.Parse(Console.ReadLine());

if (edad >= 18)
{
    Console.WriteLine("¿Tiene DPI? (s/n): ");
    int dpi = int.Parse(Console.ReadLine());

    if (dpi = "s")
        Console.WriteLine("Trámite permitido");
    else
        Console.WriteLine("Falta DPI");
}
else
    Console.WriteLine("No permitido");