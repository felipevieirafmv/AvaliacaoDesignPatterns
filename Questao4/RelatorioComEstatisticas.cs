public class RelatorioComEstatisticas : RelatorioDecorator
{
    public RelatorioComEstatisticas(IRelatorio relatorio) : base(relatorio) { }

    public override void Gerar()
    {
        base.Gerar();
        Console.WriteLine("+ Estatísticas");
    }
}
