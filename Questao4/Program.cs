IRelatorio relatorio = new RelatorioBasico();
relatorio.Gerar();

relatorio = new RelatorioComEstatisticas(relatorio);
relatorio.Gerar();

relatorio = new RelatorioComGraficos(relatorio);
relatorio.Gerar();

relatorio = new RelatorioComPDF(relatorio);
relatorio.Gerar();
