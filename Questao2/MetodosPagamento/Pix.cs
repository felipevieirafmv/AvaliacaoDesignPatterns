public class Pix : IMetodoPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"Pix: {valor}");
    }
}
