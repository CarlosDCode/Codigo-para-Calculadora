using Microsoft.Extensions.Options;
double n1, n2, total = 0;
string operacao;

Console.WriteLine("Calculadora");

Console.WriteLine("insira o primeiro numero: ");
n1 = double.Parse(Console.ReadLine());

Console.WriteLine("Insira o segundo numero: ");
n2 = double.Parse(Console.ReadLine());



Console.WriteLine("Qual operação deseja usar? + - * ou /" );
operacao = Console.ReadLine();

if (operacao == "+")
{ 
    total = (n1 + n2);
}

else if (operacao == "-")
{
    total = (n1 - n2);
}

else if (operacao == "*")
{
    total = (n1 * n2);
}

else if (operacao == "/")
    if (n2 == 0)
        {
        Console.WriteLine("todo divisor de 0 é ele mesmo logo o resultado é" + n1);
        return;
        }
            else
            {
            total = (n1 / n2);
            }


else
{
    Console.WriteLine("Invalido");
    return;
}

Console.Write("resultado é: " + total);