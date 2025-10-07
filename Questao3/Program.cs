Subject politica = new Politica();
Subject esportes = new Esportes();
Subject tecnologia = new Tecnologia();

ConcreteObserver observer1 = new ConcreteObserver(politica);
ConcreteObserver observer2 = new ConcreteObserver(esportes);
ConcreteObserver observer3 = new ConcreteObserver(tecnologia);

politica.SetState(1);
esportes.SetState(2);
tecnologia.SetState(3);
