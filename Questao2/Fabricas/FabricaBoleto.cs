public class FabricaBoleto : IFabricaPagamento
{
    public IMetodoPagamento CriarMetodoPagamento()
    {
        return new Boleto();
    }
}
