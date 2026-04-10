Console.WriteLine("Ingrese su promedio: ");
double promedio=double.Parse(Console.ReadLine());

if (promedio >= 90)
{
    Console.WriteLine("A");
}
if (promedio >= 80)
{
    Console.WriteLine("Alta");
}
else if (promedio >= 70)
{
    Console.WriteLine("C");
}
else
{
    Console.WriteLine("D");
}
