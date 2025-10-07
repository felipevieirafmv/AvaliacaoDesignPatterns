public class TransporteTerrestre : MeioTransporte
{
    public TransporteTerrestre(float distanciaKM, float pesoKG)
    {
        DistanciaKM = distanciaKM;
        PesoKG = pesoKG;
        TaxaPorMedida = 1.5f;
    }

    public override float CalcularTaxa()
    {
        return base.CalcularTaxa() + this.DistanciaKM * this.TaxaPorMedida;
    }
}
