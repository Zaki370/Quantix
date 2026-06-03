using Application.Features.Roles.Dtos;
using Domain.Enums;

namespace Application.Features.Roles;

public static class PermissionCategories
{
    private static readonly Dictionary<string, List<Permission>> _groups = new()
    {
        ["Orders"]       = [Permission.ViewOrders, Permission.CreateOrder, Permission.UpdateOrder, Permission.CancelOrder, Permission.RefundOrder, Permission.ManageOrderStatus],
        ["Products"]     = [Permission.ViewProducts, Permission.CreateProduct, Permission.UpdateProduct, Permission.DeleteProduct, Permission.ManageInventory],
        ["Customers"]    = [Permission.ViewCustomers, Permission.ManageCustomers],
        ["Finance"]      = [Permission.ViewFinance, Permission.ManagePayouts, Permission.ViewInvoices],
        ["Shipping"]     = [Permission.ViewShipments, Permission.ManageShipments],
        ["Discounts"]    = [Permission.ViewDiscounts, Permission.CreateDiscount, Permission.UpdateDiscount, Permission.DeleteDiscount],
        ["Settings"]     = [Permission.ManageSettings, Permission.ManagePaymentMethods, Permission.ManageShippingMethods],
        ["User & Roles"] = [Permission.ViewUsers, Permission.ManageUsers, Permission.ManageRoles, Permission.AssignRoles],
        ["Analytics"]    = [Permission.ViewAnalytics, Permission.Test],
    };

    public static List<PermissionGroupDto> All
    {
        get
        {
            var grouped = _groups
                .Select(kvp => new PermissionGroupDto(
                    kvp.Key,
                    kvp.Value.Select(p => p.ToString()).ToList()))
                .ToList();

            var assigned = _groups.Values.SelectMany(x => x).ToHashSet();
            var other = Enum.GetValues<Permission>()
                .Where(p => !assigned.Contains(p))
                .Select(p => p.ToString())
                .ToList();

            if (other.Count > 0)
                grouped.Add(new PermissionGroupDto("Other", other));

            return grouped;
        }
    }
}
