public abstract class RelatorioDecorator : IRelatorio
{
    protected IRelatorio relatorio;

    public RelatorioDecorator(IRelatorio relatorio)
    {
        this.relatorio = relatorio;
    }

    public virtual void Gerar()
    {
        relatorio.Gerar();
    }
}
