using PackageTrackingSystem.Models;

namespace PackageTrackingSystem.Interfaces;

public interface IObserver
{
    void Update(Package package);
}