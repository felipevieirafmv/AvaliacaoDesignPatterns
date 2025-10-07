public class RelatorioComPDF : RelatorioDecorator
{
    public RelatorioComPDF(IRelatorio relatorio) : base(relatorio) { }

    public override void Gerar()
    {
        base.Gerar();
        Console.WriteLine("+ PDF");
    }
}
