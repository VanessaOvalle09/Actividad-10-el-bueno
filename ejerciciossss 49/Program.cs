Console.WriteLine("Ingrese su dia de la semana en numero: ");
int numero=int.Parse(Console.ReadLine());

if (numero > 0 && numero <= 5)
{
    Console.WriteLine("Entre semana");
}
else
{
    Console.WriteLine("Fin de semana");
}
