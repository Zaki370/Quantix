using System.Text.Json.Serialization;

namespace Domain.Enums;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Permission
{
    // Orders
    ViewOrders,
    CreateOrder,
    UpdateOrder,
    CancelOrder,
    RefundOrder,
    ManageOrderStatus,

    // Products
    ViewProducts,
    CreateProduct,
    UpdateProduct,
    DeleteProduct,
    ManageInventory,

    // Customers
    ViewCustomers,
    ManageCustomers,

    // Finance
    ViewFinance,
    ManagePayouts,
    ViewInvoices,

    // Shipping
    ViewShipments,
    ManageShipments,

    // Discounts
    ViewDiscounts,
    CreateDiscount,
    UpdateDiscount,
    DeleteDiscount,

    // Settings
    ManageSettings,
    ManagePaymentMethods,
    ManageShippingMethods,

    // User & Roles
    ViewUsers,
    ManageUsers,
    ManageRoles,
    AssignRoles,

    // Analytics
    ViewAnalytics,
        Test,
}
