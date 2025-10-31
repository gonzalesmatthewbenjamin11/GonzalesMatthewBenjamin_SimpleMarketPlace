// Models/Enums.cs
namespace CODmarketplace.Models
{
    // Defines the button-driven COD transaction workflow
    public enum TransactionStatus
    {
        Interested = 0,          // Buyer clicks "Is this still available?"
        SellerRespondedYes = 1,  // Seller confirms availability
        SellerRespondedNo = 2,   // Seller declines
        AddressProvided = 3,     // Buyer provides shipping address
        SellerAccepted = 4,      // Seller accepts address and COD
        ShipmentScheduled = 5,   // System sets shipment to 2 days from accept
        Cancelled = 6            // Buyer cancels before seller acceptance
    }
}
