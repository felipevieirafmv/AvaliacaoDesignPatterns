IFabricaPagamento fabricaPagamento = new FabricaPix();
GeradorPagamento geradorPagamento = new GeradorPagamento(fabricaPagamento);
geradorPagamento.GerarPagamento(100);