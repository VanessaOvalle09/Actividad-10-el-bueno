Console.WriteLine("Ingrese estatura: ");
double estatura=double.Parse(Console.ReadLine());

if (estatura < 150)
{
    Console.WriteLine("Baja");
}
else if (estatura < 170)
{
    Console.WriteLine("Media");
}
else
{
    Console.WriteLine("Alta");
}
