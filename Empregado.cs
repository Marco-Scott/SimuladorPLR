public class Empregado
{
    public float RemuneracaoBase { get; set; }
    public float PercentualReajuste { get; set; }

    public Empregado(float remuneracaoBase, float percentualReajuste)
    {
        RemuneracaoBase = remuneracaoBase;
        PercentualReajuste = percentualReajuste;
    }

    public float NovaRemuneracao()
    {
        return RemuneracaoBase * (1 + PercentualReajuste / 100);
    }
}