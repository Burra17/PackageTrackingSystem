using PackageTrackingSystem.Models;
using PackageTrackingSystem.Observers;

namespace PackageTrackingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Startar Package Tracking System...\n");

            // 1. Skapa vårt Subject (Paketet)
            Package myPackage = new Package("PKG-123456789");

            // 2. Skapa våra Observers (Lyssnarna)
            CustomerDisplay customerDisplay = new CustomerDisplay();
            WarehouseLogger warehouseLogger = new WarehouseLogger();
            AdminAudit adminAudit = new AdminAudit();

            // 3. Koppla prenumeranterna till paketet (Attach)
            myPackage.Attach(customerDisplay);
            myPackage.Attach(warehouseLogger);
            myPackage.Attach(adminAudit);

            // 4. Simulera att paketet rör sig och byter status
            Console.WriteLine("--- Uppdaterar status till Shipped ---");
            myPackage.Status = PackageStatus.Shipped;

            Console.WriteLine("\n--- Uppdaterar status till InTransit ---");
            myPackage.Status = PackageStatus.InTransit;

            // Testa att ta bort en lyssnare (Admin behöver t.ex. inte veta när det är levererat)
            myPackage.Detach(adminAudit);

            Console.WriteLine("\n--- Uppdaterar status till Delivered (Admin lyssnar inte längre) ---");
            myPackage.Status = PackageStatus.Delivered;

            Console.ReadLine();
        }
    }
}