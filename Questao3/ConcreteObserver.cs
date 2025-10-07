public class ConcreteObserver : AbsObserver
{
    public ConcreteObserver(Subject subject)
    {
        this.subject = subject;
        this.subject.Attach(this);
    }

    public void RemoveObserver()
    {
        this.subject?.Detach(this);
    }

    public override void Update()
    {
        Console.WriteLine($"Inscrito no {this.subject?.Name}");
    }
}
