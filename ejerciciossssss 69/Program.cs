Console.WriteLine("Ingrese una opcion (1-3)");
int opcion=int.Parse(Console.ReadLine());

if (opcion ==1)
{
    Console.WriteLine("Guardar");
}
if (opcion ==2)
{
    Console.WriteLine("Editar");
}
else if (opcion ==3)
{
    Console.WriteLine("Salir");
}
else
{
    Console.WriteLine("Opcion invalida");
}

