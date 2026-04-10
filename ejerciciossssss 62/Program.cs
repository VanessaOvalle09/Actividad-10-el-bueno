Console.WriteLine("Ingrese su velocidad: ");
double velocidad=double.Parse(Console.ReadLine());

if (velocidad < 20)
{
    Console.WriteLine("Lenta");
}
else if (velocidad <= 60)
{
    Console.WriteLine("Normal");
}
else
{
    Console.WriteLine("Rapida");
}
