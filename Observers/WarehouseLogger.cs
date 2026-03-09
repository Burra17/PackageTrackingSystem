using System;
using PackageTrackingSystem.Interfaces;
using PackageTrackingSystem.Models;

namespace PackageTrackingSystem.Observers;

public class WarehouseLogger : IObserver
{
    public void Update(Package package)
    {
        Console.WriteLine($"[Lagerlogg {DateTime.Now:HH:mm:ss}] Paket {package.TrackingNumber} uppdaterades till {package.Status}");
    }
}