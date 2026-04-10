Console.WriteLine("Ingrese el clima con un numero: ");
int numero=int.Parse(Console.ReadLine());

if (numero==1)
{
    Console.WriteLine("Soleado");
}
if (numero==2)
{
    Console.WriteLine("Nublado");
}
else if (numero==3)
{
    Console.WriteLine("Lluvia");
}
else
{
    Console.WriteLine("Desconocido");
}
