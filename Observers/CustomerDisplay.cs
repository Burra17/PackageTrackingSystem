using PackageTrackingSystem.Interfaces;
using PackageTrackingSystem.Models;

namespace PackageTrackingSystem.Observers;

public class CustomerDisplay : IObserver
{
    public void Update(Package package)
    {
        Console.WriteLine($"[Kundskärm] Hej! Ditt paket ({package.TrackingNumber}) har nu status: {package.Status}");
    }
}