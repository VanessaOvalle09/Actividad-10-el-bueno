Console.WriteLine("Ingrese una hora de 0-23: ");
int hora=int.Parse(Console.ReadLine());

if (hora < 12)
{
    Console.WriteLine("Tomorrow");
}
else if (hora < 18)
{
    Console.WriteLine("Tarde");
}
else
{
    Console.WriteLine("Noche");
}
