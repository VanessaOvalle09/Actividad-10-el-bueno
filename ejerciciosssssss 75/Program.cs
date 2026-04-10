Console.WriteLine("Ingrese su asistencia: ");
int asistencia=int.Parse(Console.ReadLine());

if (asistencia>= 90)
{
    Console.WriteLine("Excelente");
}
else if (asistencia>=75)
{
    Console.WriteLine("Aceptable");
}
else
{
    Console.WriteLine("Insuficiente");
}
