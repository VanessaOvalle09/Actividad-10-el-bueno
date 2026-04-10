Console.WriteLine("Ingrese su bateria: ");
double bateria=double.Parse(Console.ReadLine());

if (bateria>=80)
{
    Console.WriteLine("Alta");
}
else if (bateria>=30)
{
    Console.WriteLine("Media");
}
else
{
    Console.WriteLine("Baja");
} 
    