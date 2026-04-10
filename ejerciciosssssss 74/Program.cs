Console.WriteLine("Ingrese sus meses de experiencia: ");
int mes=int.Parse(Console.ReadLine());

if (mes == 0)
{
    Console.WriteLine("Sin Experiencia");
}
if (mes < 12)
{
    Console.WriteLine("Junior");
}
else if (mes < 36)
{
    Console.WriteLine("Intermedio");
}
else
{
    Console.WriteLine("Senior");
}
