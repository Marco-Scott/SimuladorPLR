public class Calculadora
{
    private Empregado empregadoCEF;

    public Calculadora(Empregado empregadoCEF)
    {
        this.empregadoCEF = empregadoCEF;
    }

    private float MenorValor(float a, float b)
    {
        return (a < b) ? a : b;
    }

    public float PLRBasica()
    {
        float valor90 = empregadoCEF.NovaRemuneracao() * 0.9f;
        float soma = valor90 + Parametros.AdicionalFixo;
        return MenorValor(soma, Parametros.TetoIndividualPLR);
    }
    public float PLRAdicional()
    {
        float valorPorEmpregado = (float)(Parametros.LucroRecorrente * 0.022 / Parametros.NumeroEmpregados);
        return MenorValor(valorPorEmpregado, Parametros.TetoParcelaAdicional);
    }

    public float PLRSocial()
    {
        return (float)(Parametros.LucroRecorrente * 0.04 / Parametros.NumeroEmpregados);
    }

    public float PLRTotal()
    {
        float totalCalculado = PLRBasica() + PLRAdicional() + PLRSocial();
        float tetoTotal = empregadoCEF.NovaRemuneracao() * Parametros.MultiplicadorTetoTotalPLR;
        return MenorValor(totalCalculado, tetoTotal);
    }
    public float PrimeiraParcela()
    {
        return PLRTotal() * 0.54f;
    }

    public float SegundaParcela()
    {
        return PLRTotal() - PrimeiraParcela();
    }
}