public class Relatorio
{
    public static void Gerar(Empregado empregadoCEF, Calculadora calc, string nomeUsuario)
    {
        Console.WriteLine($"\nSimulador de PLR");
        Console.WriteLine($"{nomeUsuario}");
        Console.WriteLine("(Cálculo Extra-oficial)\n");

        Console.WriteLine($"Remuneração Base: R$ {empregadoCEF.RemuneracaoBase:F2}");
        Console.WriteLine($"Nova Remuneração Base: R$ {empregadoCEF.NovaRemuneracao():F2}");
        Console.WriteLine($"PLR Básica: R$ {calc.PLRBasica():F2}");
        Console.WriteLine($"PLR FENABAN: R$ {calc.PLRAdicional():F2}");
        Console.WriteLine($"PLR Social: R$ {calc.PLRSocial():F2}");
        Console.WriteLine($"PLR Total: R$ {calc.PLRTotal():F2}");

        Console.WriteLine($"\nParcela Setembro/2025: R$ {calc.PrimeiraParcela():F2}");
        Console.WriteLine($"Parcela Março/2026: R$ {calc.SegundaParcela():F2}");
    }
}