Console.WriteLine("Ingrese un numero: ");
int numero=int.Parse(Console.ReadLine());

if (numero >= 90)
{
    Console.WriteLine("Excelente.");
}
else if (numero >= 60)
{
    Console.WriteLine("Aprobado.");
}
else
{
    Console.WriteLine("Reprobado");
}
