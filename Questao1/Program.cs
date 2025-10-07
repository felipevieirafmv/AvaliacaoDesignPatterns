TransporteTerrestre transporteTerrestre = new TransporteTerrestre(100, 100);
TransporteAereo transporteAereo = new TransporteAereo(100, 100);
TransporteMaritimo transporteMaritimo = new TransporteMaritimo(100, 100);

Console.WriteLine(transporteTerrestre.CalcularTaxa());
Console.WriteLine(transporteAereo.CalcularTaxa());
Console.WriteLine(transporteMaritimo.CalcularTaxa());
