Console.WriteLine("Ingrese su edad: ");
int edad =int.Parse(Console.ReadLine());

if (edad <5)
{
    Console.WriteLine("Preescolar");
}
if (edad <12)
{
    Console.WriteLine("Primaria");
}
else if (edad <18)
{
    Console.WriteLine("Basicos");
}
else
{
    Console.WriteLine("Diversificado/Adulto");
}