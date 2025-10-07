public class RelatorioComGraficos : RelatorioDecorator
{
    public RelatorioComGraficos(IRelatorio relatorio) : base(relatorio) { }

    public override void Gerar()
    {
        base.Gerar();
        Console.WriteLine("+ Gráficos");
    }
}
