public class FabricaCredito : IFabricaPagamento
{
    public IMetodoPagamento CriarMetodoPagamento()
    {
        return new Credito();
    }
}
