using PackageTrackingSystem.Interfaces;

namespace PackageTrackingSystem.Models;

public class Package : ISubject
{
    // En privat lista som håller koll på alla prenumeranter
    private List<IObserver> _observers = new List<IObserver>();
    private PackageStatus _status;

    public string TrackingNumber { get; private set; }

    // När statusen sätts till ett nytt värde, meddelar vi alla direkt!
    public PackageStatus Status
    {
        get { return _status; }
        set
        {
            _status = value;
            Notify(); // <-- Här är Observer-mönstrets hemlighet
        }
    }

    public Package(string trackingNumber)
    {
        TrackingNumber = trackingNumber;
        _status = PackageStatus.Registered;
    }

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify()
    {
        // Gå igenom alla som lyssnar och skicka paketet till dem
        foreach (var observer in _observers)
        {
            observer.Update(this);
        }
    }
}