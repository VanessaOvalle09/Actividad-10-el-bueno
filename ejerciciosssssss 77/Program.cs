Console.WriteLine("Ingrese usuario: ");
string usuario = Console.ReadLine();

if (usuario == "admin")
{
    Console.WriteLine("Ingrese clave: ");
    string clave = Console.ReadLine();

    if (clave == "1234")
        Console.WriteLine("Acceso total");
    else
        Console.WriteLine("Clave incorrecta");
}
else
    Console.WriteLine("Usuario no válido");

