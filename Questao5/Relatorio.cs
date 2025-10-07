public class Relatorio : IDocumento
{
    public string Cor { get; set; } = "Preto";
    public string Fonte { get; set; } = "Calibri";
    public string Logo { get; set; } = "Logo Padrão";

    public IDocumento Clone()
    {
        return new Relatorio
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
        Console.WriteLine($"Relatório - Cor: {Cor}, Fonte: {Fonte}, Logo: {Logo}");
    }
}
