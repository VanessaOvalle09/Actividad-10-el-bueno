Console.WriteLine("Ingrese su temperatura: ");
int temperatura = int.Parse(Console.ReadLine());

if (temperatura < 15)
{
    Console.WriteLine("Frio");
}
else if (temperatura<=25)
{
    Console.WriteLine("Templado");
}
else
{
    Console.WriteLine("Calor");
}