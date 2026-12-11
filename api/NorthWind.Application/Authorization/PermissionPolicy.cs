namespace NorthWind.Application.Authorization;

public sealed class PermissionPolicy
{
    public EntityPermission Customers(NorthwindRole role) => role switch
    {
        NorthwindRole.SalesRep => EntityPermission.Own,
        NorthwindRole.SalesManager => EntityPermission.Team,
        NorthwindRole.Leadership or NorthwindRole.FulfillmentLogisticsCoordinator
            or NorthwindRole.DataAnalyst => EntityPermission.Read,
        NorthwindRole.Admin => EntityPermission.Manage,
        _ => EntityPermission.None
    };

    public EntityPermission Orders(NorthwindRole role) => role switch
    {
        NorthwindRole.SalesRep => EntityPermission.Own,
        NorthwindRole.SalesManager => EntityPermission.Team,
        NorthwindRole.Leadership or NorthwindRole.InventoryPurchasingCoordinator
            or NorthwindRole.DataAnalyst => EntityPermission.Read,
        NorthwindRole.FulfillmentLogisticsCoordinator or NorthwindRole.Admin => EntityPermission.Manage,
        _ => EntityPermission.None
    };

    public EntityPermission OrderDetails(NorthwindRole role) => Orders(role);

    public EntityPermission Products(NorthwindRole role) => role switch
    {
        NorthwindRole.InventoryPurchasingCoordinator or NorthwindRole.Admin => EntityPermission.Manage,
        NorthwindRole.SalesRep or NorthwindRole.SalesManager or NorthwindRole.Leadership
            or NorthwindRole.FulfillmentLogisticsCoordinator or NorthwindRole.DataAnalyst => EntityPermission.Read,
        _ => EntityPermission.None
    };

    public EntityPermission Categories(NorthwindRole role) => role switch
    {
        NorthwindRole.InventoryPurchasingCoordinator or NorthwindRole.Admin => EntityPermission.Manage,
        NorthwindRole.SalesRep or NorthwindRole.SalesManager or NorthwindRole.Leadership
            or NorthwindRole.FulfillmentLogisticsCoordinator or NorthwindRole.DataAnalyst => EntityPermission.Read,
        _ => EntityPermission.None
    };

    public EntityPermission Suppliers(NorthwindRole role) => role switch
    {
        NorthwindRole.InventoryPurchasingCoordinator or NorthwindRole.Admin => EntityPermission.Manage,
        NorthwindRole.Leadership or NorthwindRole.DataAnalyst => EntityPermission.Read,
        _ => EntityPermission.None
    };

    public EntityPermission Employees(NorthwindRole role) => role switch
    {
        NorthwindRole.SalesRep => EntityPermission.Own,
        NorthwindRole.SalesManager => EntityPermission.Team,
        NorthwindRole.Leadership or NorthwindRole.DataAnalyst => EntityPermission.Read,
        NorthwindRole.Admin => EntityPermission.Manage,
        _ => EntityPermission.None
    };

    public EntityPermission Shippers(NorthwindRole role) => role switch
    {
        NorthwindRole.FulfillmentLogisticsCoordinator or NorthwindRole.Admin => EntityPermission.Manage,
        NorthwindRole.Leadership or NorthwindRole.DataAnalyst => EntityPermission.Read,
        _ => EntityPermission.None
    };

    public EntityPermission Territories(NorthwindRole role) => role switch
    {
        NorthwindRole.SalesRep => EntityPermission.Assigned,
        NorthwindRole.SalesManager => EntityPermission.Team,
        NorthwindRole.Leadership or NorthwindRole.DataAnalyst => EntityPermission.Read,
        NorthwindRole.Admin => EntityPermission.Manage,
        _ => EntityPermission.None
    };

    public EntityPermission Regions(NorthwindRole role) => role switch
    {
        NorthwindRole.SalesRep or NorthwindRole.SalesManager or NorthwindRole.Leadership
            or NorthwindRole.DataAnalyst or NorthwindRole.Admin => EntityPermission.Read,
        _ => EntityPermission.None
    };

    public void RequireRead(EntityPermission permission)
    {
        if (permission is EntityPermission.None)
            throw new Exceptions.ForbiddenException("The current role cannot read this resource.");
    }

    public void RequireManage(EntityPermission permission)
    {
        if (permission is not EntityPermission.Manage)
            throw new Exceptions.ForbiddenException("The current role cannot manage this resource.");
    }
}
