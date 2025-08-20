using System;

class Program
{
    static void Main()
    {
        Console.Write("Informe seu nome: ");
        string nomeUsuario = Console.ReadLine().Trim();

        Console.Write("Informe o valor da remuneração base: R$ ");
        float remuneracao = float.Parse(Console.ReadLine());

        Console.Write("Informe o percentual de reajuste (%): ");
        float percentualReajuste = float.Parse(Console.ReadLine());

        Empregado empregadoCEF = new Empregado(remuneracao, percentualReajuste);
        Calculadora calc = new Calculadora(empregadoCEF);
        Relatorio.Gerar(empregadoCEF, calc, nomeUsuario);
    }
}
