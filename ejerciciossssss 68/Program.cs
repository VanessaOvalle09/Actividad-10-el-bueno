Console.WriteLine("Ingrese un dia (1-7)");
int dia=int.Parse(Console.ReadLine());

if (dia == 1)
{
    Console.WriteLine("Lunes");
}
if (dia == 2)
{
    Console.WriteLine("Martes");
}
else if (dia == 3)
{
    Console.WriteLine("Miercoles");
}
else
{
    Console.WriteLine("Otro dia");
}
