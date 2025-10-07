public class Subject
{
    private List<AbsObserver> observers = new List<AbsObserver>();
    private int state;
    public string? Name { get; set; }

    public int GetState()
    {
        return state;
    }

    public void SetState(int state)
    {
        this.state = state;
        this.Notify();
    }

    public void Attach(AbsObserver observer)
    {
        this.observers.Add(observer);
    }

    public void Detach(AbsObserver observer)
    {
        this.observers.Remove(observer);
    }

    private void Notify()
    {
        foreach (var observer in observers)
        {
            observer.Update();
        }
    }
    
}
