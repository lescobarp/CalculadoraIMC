
Console.Write("Ingrese su peso (kg): ");
double peso = Convert.ToDouble(Console.ReadLine());
Console.Write("Ingrese su altura en m: ");
double altura = Convert.ToDouble(Console.ReadLine());
if (peso >= 5 && peso <= 450)
{
    if (altura >= 0.6 && altura <= 2.5)
    {
        double imc = peso / Math.Pow(altura, 2);
        Console.WriteLine("Tu IMC es: " + imc);
        if (imc < 18.5)
        {
            Console.WriteLine("Su diagnóstico es Bajo Peso");
        }
        else if (imc >= 18.5 && imc <= 24.9)
        {
            Console.WriteLine("Su diagnóstico es Peso Normal");
        }
        else if (imc >= 25 && imc <= 29.9)
        {
            Console.WriteLine("Su diagnóstico es Sobrepeso");
        }
        else if (imc >= 30)
        {
            Console.WriteLine("Su diagnóstico es Obesidad");
        }
    }
    else
    {
        Console.WriteLine("Altura no válida");
    }
}
 else
 {
    Console.WriteLine("Peso no válido");
 }