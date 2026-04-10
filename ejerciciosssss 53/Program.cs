Console.WriteLine("Ingrese su edad: ");
int edad=int.Parse(Console.ReadLine());

if (edad <12)
{
    Console.WriteLine("Chiquito.");
}
else if (edad < 18)
{
    Console.WriteLine("Adolescente");
}
else
{
    Console.WriteLine("Adulto");
}
