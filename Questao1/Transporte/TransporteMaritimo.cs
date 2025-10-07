public class TransporteMaritimo : MeioTransporte
{
    public TransporteMaritimo(float distanciaKM, float pesoKG)
    {
        DistanciaKM = distanciaKM;
        PesoKG = pesoKG;
        TaxaPorMedida = 0.5f;
    }

    public override float CalcularTaxa()
    {
        return base.CalcularTaxa() + this.PesoKG * this.TaxaPorMedida;
    }
}
