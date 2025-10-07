public class GeradorPagamento
{
    private IFabricaPagamento fabricaPagamento;
    public GeradorPagamento(IFabricaPagamento fabricaPagamento)
    {
        this.fabricaPagamento = fabricaPagamento;
    }

    public void GerarPagamento(double valor)
    {
        IMetodoPagamento metodoPagamento = fabricaPagamento.CriarMetodoPagamento();
        metodoPagamento.Pagar(valor);
    }
}
