public class FabricaPix : IFabricaPagamento
{
    public IMetodoPagamento CriarMetodoPagamento()
    {
        return new Pix();
    }
}
