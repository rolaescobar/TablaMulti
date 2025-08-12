
Console.WriteLine("Ingrese un número positivo");
int numero = Convert.ToInt32(Console.ReadLine());

//Validar número positivo
while (numero <= 0)
{
    Console.WriteLine("El número debe ser positivo, intentar de nuevo");
    Console.WriteLine("Ingrese un número positivo");
     numero = Convert.ToInt32(Console.ReadLine());
}

//Tabla de multiplicar:

int i = 1;
while (i <= 100)
{
    Console.WriteLine($"{numero} x {i} = {numero * i}");
    i++;
}


Console.WriteLine("Fin del programa");