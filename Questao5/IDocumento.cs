public interface IDocumento
{
    public IDocumento Clone();
    public void Personalizar(string cor, string fonte, string logo);
    public void Exibir();
}
