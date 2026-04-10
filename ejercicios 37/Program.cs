Console.WriteLine("Ingrese su a;o");
int fecha=int.Parse(Console.ReadLine());

if (fecha % 4 == 0 && fecha % 100 !=0 && fecha % 400 == 0)
{
    Console.WriteLine("Si es bisiesto.");
}
else
{
    Console.WriteLine("No es bisiesto.");
}
