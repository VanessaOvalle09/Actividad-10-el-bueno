Console.WriteLine("Ingrese su puntaje: ");
int puntos=int.Parse(Console.ReadLine());

if (puntos >= 80)
{
    Console.WriteLine("Alto");
}
else if (puntos >= 50)
{
    Console.WriteLine("Medio");
}
else
{
    Console.WriteLine("Bajo");
}
