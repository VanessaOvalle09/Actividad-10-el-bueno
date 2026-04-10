Console.WriteLine("Ingrese sus dias de atraso: ");
int dias=int.Parse(Console.ReadLine());

if (dias == 0)
{
    Console.WriteLine("A");
}
else if (dias <= 5)
{
    Console.WriteLine("Leve retraso");
}
else
{
    Console.WriteLine("Atraso");
}
