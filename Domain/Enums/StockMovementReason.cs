namespace Domain.Enums;

public enum StockMovementReason
{
    Purchase,       // Wareneingang
    Sale,           // Warenausgang
    Transfer,       // Lagertransfer
    Correction,     // Inventurkorrektur
    Reservation,    // Reservierung
    Release,        // Reservierung aufgehoben
    Adjustment      // Manuelle Anpassung
}

