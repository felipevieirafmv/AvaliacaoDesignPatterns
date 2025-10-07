public class Boleto : IMetodoPagamento
{
    public void Pagar(double valor)
    {
        Console.WriteLine($"Boleto: {valor}");
    }
}
