using Domain.Enums;

namespace Infrastructure.Persistence.Seed;

public static class DefaultRolePermissions
{
    public static readonly Dictionary<string, Permission[]> Mapping = new()
    {
        ["Admin"] = Enum.GetValues<Permission>(),

        ["ShopManager"] = new[]
        {
            Permission.ViewOrders, Permission.CreateOrder, Permission.UpdateOrder,
            Permission.CancelOrder, Permission.RefundOrder, Permission.ManageOrderStatus,

            Permission.ViewProducts, Permission.CreateProduct, Permission.UpdateProduct,
            Permission.DeleteProduct, Permission.ManageInventory, Permission.ViewCustomers, 
            Permission.ManageCustomers, Permission.ViewFinance, Permission.ViewInvoices,

            Permission.ViewShipments, Permission.ManageShipments, Permission.ViewDiscounts, 
            Permission.CreateDiscount, Permission.UpdateDiscount, Permission.DeleteDiscount,

            Permission.ManageSettings, Permission.ManagePaymentMethods, Permission.ManageShippingMethods,

            Permission.ViewUsers, Permission.ViewAnalytics
        },

        ["Warehouse"] = new[]
        {
            Permission.ViewOrders, Permission.ManageOrderStatus, Permission.ViewProducts, 
            Permission.ManageInventory, Permission.ViewShipments, Permission.ManageShipments
        },

        ["Support"] = new[]
        {
            Permission.ViewOrders, Permission.CancelOrder, Permission.RefundOrder, 
            Permission.UpdateOrder, Permission.ViewCustomers, Permission.ManageCustomers,
            Permission.ViewProducts, Permission.ViewShipments, Permission.ViewDiscounts
        },

        ["ProductManager"] = new[]
        {
            Permission.ViewProducts, Permission.CreateProduct, Permission.UpdateProduct,
            Permission.DeleteProduct, Permission.ManageInventory, Permission.ViewDiscounts, 
            Permission.ViewOrders
        },

        ["Finance"] = new[]
        {
            Permission.ViewFinance, Permission.ManagePayouts, Permission.ViewInvoices,
            Permission.ViewOrders, Permission.ViewCustomers, Permission.ViewAnalytics
        },

        ["Marketing"] = new[]
        {
            Permission.ViewDiscounts, Permission.CreateDiscount, Permission.UpdateDiscount,
            Permission.DeleteDiscount, Permission.ViewProducts, Permission.ViewOrders
        },

        ["Viewer"] = Enum.GetValues<Permission>()
            .Where(p => p.ToString().StartsWith("View"))
            .ToArray()
    };
}
