public class Proposta : IDocumento
{
    public string Cor { get; set; } = "Verde";
    public string Fonte { get; set; } = "Times";
    public string Logo { get; set; } = "Logo Padrão";

    public IDocumento Clone()
    {
        return new Proposta
        {
            Cor = this.Cor,
            Fonte = this.Fonte,
            Logo = this.Logo
        };
    }

    public void Personalizar(string cor, string fonte, string logo)
    {
        Cor = cor;
        Fonte = fonte;
        Logo = logo;
    }

    public void Exibir()
    {
        Console.WriteLine($"Proposta - Cor: {Cor}, Fonte: {Fonte}, Logo: {Logo}");
    }
}
