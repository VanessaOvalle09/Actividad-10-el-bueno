Console.WriteLine("Ingrese una nota: ");
double nota = double.Parse(Console.ReadLine());

if (nota<60)
{
    Console.WriteLine("Reprobado");
}
else if (nota < 80)
{
    Console.WriteLine("Aprobado");
}
else
{
    Console.WriteLine("Excelente");
}
