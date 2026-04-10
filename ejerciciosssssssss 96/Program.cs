Console.WriteLine("¿Correo correcto? (1=Si, 0=No): ");
int correo = int.Parse(Console.ReadLine());

if (correo == 1)
{
    Console.WriteLine("¿Se envió? (1=Si, 0=No): ");
    int envio = int.Parse(Console.ReadLine());

    if (envio == 1)
        Console.WriteLine("Enviado");
    else
        Console.WriteLine("Error al enviar");
}
else
    Console.WriteLine("Correo inválido");
