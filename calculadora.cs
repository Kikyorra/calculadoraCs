Console.WriteLine("=== Calculadora ===");

Console.Write("Digite o primeiro número: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Digite a operação (+, -, *, /): ");
string operacao = Console.ReadLine();

Console.Write("Digite o segundo número: ");
double num2 = double.Parse(Console.ReadLine());

double resultado = 0;

if (operacao == "+")
{
    resultado = num1 + num2;
}
else if (operacao == "-")
{
    resultado = num1 - num2;
}
else if (operacao == "*")
{
    resultado = num1 * num2;
}
else if (operacao == "/")
{
    if (num2 != 0)
    {
        resultado = num1 / num2;
    }
    else
    {
        Console.WriteLine("Não é possível dividir por zero.");
        return;
    }
}
else
{
    Console.WriteLine("Operação inválida.");
    return;
}

Console.WriteLine($"Resultado: {resultado}");