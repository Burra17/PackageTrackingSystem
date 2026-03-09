using PackageTrackingSystem.Interfaces;
using PackageTrackingSystem.Models;

namespace PackageTrackingSystem.Observers;

public class AdminAudit : IObserver
{
    public void Update(Package package)
    {
        Console.WriteLine($"[Admin Audit] SYSTEMVARNING: Ändring registrerad för kolli {package.TrackingNumber} -> {package.Status}.");
    }
}