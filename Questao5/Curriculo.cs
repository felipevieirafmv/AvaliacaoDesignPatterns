public class Curriculo : IDocumento
{
    public string Cor { get; set; } = "Azul";
    public string Fonte { get; set; } = "Arial";
    public string Logo { get; set; } = "Logo Padrão";

    public IDocumento Clone()
    {
        return new Curriculo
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
        Console.WriteLine($"Currículo - Cor: {Cor}, Fonte: {Fonte}, Logo: {Logo}");
    }
}
