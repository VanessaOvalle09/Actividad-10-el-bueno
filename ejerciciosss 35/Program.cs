Console.WriteLine("Ingrese su saldo: ");
int saldo=int.Parse(Console.ReadLine());
Console.WriteLine("Ingrese el precio: ");
int precio=int.Parse(Console.ReadLine());

if (saldo >= precio)
{
    Console.WriteLine("Compra realizada.");
}
else
{
    Console.WriteLine("Saldo insuficiente.");
}
