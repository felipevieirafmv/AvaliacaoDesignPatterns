public class RelatorioBasico : IRelatorio
{
    public virtual void Gerar()
    {
        Console.WriteLine("Relatório básico");
    }
}
