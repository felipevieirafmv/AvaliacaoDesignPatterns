IDocumento curriculoOriginal = new Curriculo();
IDocumento propostaOriginal = new Proposta();
IDocumento relatorioOriginal = new Relatorio();

Console.WriteLine("Modelos originais:");
curriculoOriginal.Exibir();
propostaOriginal.Exibir();
relatorioOriginal.Exibir();

Console.WriteLine("\nCriando cópias personalizadas:");

IDocumento curriculoCliente1 = curriculoOriginal.Clone();
curriculoCliente1.Personalizar("Vermelho", "Helvetica", "Logo Cliente 1");
curriculoCliente1.Exibir();

IDocumento propostaCliente2 = propostaOriginal.Clone();
propostaCliente2.Personalizar("Roxo", "Georgia", "Logo Cliente 2");
propostaCliente2.Exibir();

IDocumento relatorioCliente3 = relatorioOriginal.Clone();
relatorioCliente3.Personalizar("Azul", "Verdana", "Logo Cliente 3");
relatorioCliente3.Exibir();
