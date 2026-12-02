Console.WriteLine("Carlos escolha entre pedra, papel e tesoura:" );

string escolhacarlos = Console.ReadLine();

Console.WriteLine("Pedro escolha entre pedra, papel e tesoura: " );

string escolhapedro = Console.ReadLine();

if ((escolhacarlos != "pedra" && escolhacarlos != "tesoura" && escolhacarlos != "papel") ||
(escolhapedro!= "pedra" && escolhapedro != "tesoura" && escolhapedro != "papel"))

{
Console.WriteLine("Escolha invalida");
}

else if (escolhacarlos == escolhapedro)
{
Console.WriteLine("Empate");
}

else if ((escolhacarlos == "pedra" && escolhapedro == "tesoura") ||
(escolhacarlos == "tesoura" && escolhapedro == "papel") ||
(escolhacarlos == "papel" && escolhapedro == "pedra"))
{
Console.WriteLine("Vitoria de carlos");
}

else
{
Console.WriteLine("Vitoria de Pedro");
}