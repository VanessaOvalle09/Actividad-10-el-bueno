Console.WriteLine("Ingrese su calificacion ");
int calificacion=int.Parse(Console.ReadLine());

if (calificacion >= 95)
{
    Console.WriteLine("Sobresaliete");
}
if (calificacion >= 85)
{
    Console.WriteLine("Muy Bueno");
}
else if (calificacion >= 70)
{
    Console.WriteLine("Bueno");
}
else
{
    Console.WriteLine("Regular");
}
