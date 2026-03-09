# PackageTrackingSystem

En enkel övning som visar Observer-mönstret i C#/.NET.

Ett paket (`Package`) agerar **Subject** och meddelar automatiskt alla registrerade **Observers** när dess status ändras — utan att paketet behöver veta vilka som lyssnar.

## Struktur

- `ISubject` / `IObserver` — Interfacen som definierar kontraktet
- `Package` — Subject som håller status och notifierar observers
- `CustomerDisplay`, `WarehouseLogger`, `AdminAudit` — Tre observers med olika reaktioner på statusändringar

## Kör projektet

```bash
dotnet run
```
