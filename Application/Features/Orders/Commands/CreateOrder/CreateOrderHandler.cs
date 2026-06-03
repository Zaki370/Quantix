using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Interfaces.Repositories;
using Application.Common.Settings;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.Extensions.Options;

namespace Application.Features.Orders.Commands.CreateOrder;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly ICurrentUserService _currentUserService;
    //private readonly IStockRepositoryCommand _stockCommand;
    private readonly IOrderRepositoryCommand _orderCommand;
    private readonly IOrderItemRepositoryCommand _orderItemCommand;
    //private readonly IProductVariantRepositoryQuery _variantQuery;
    //private readonly IProductRepositoryQuery _productQuery;
    private readonly IOrderRepositoryQuery _orderQuery;
    private readonly IUserRepositoryQuery _userQuery;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ShopSettings _shopSettings;

    public CreateOrderHandler(
        ICurrentUserService currentUserService,
        //IStockRepositoryCommand stockCommand,
        IOrderRepositoryCommand orderCommand,
        IOrderItemRepositoryCommand orderItemCommand,
        //IProductVariantRepositoryQuery variantQuery,
        //IProductRepositoryQuery productQuery,
        IOrderRepositoryQuery orderQuery,
        IUserRepositoryQuery userQuery,
        IUnitOfWork unitOfWork,
        IOptions<ShopSettings> shopSettings)
    {
        _currentUserService = currentUserService;
        //_stockCommand = stockCommand;
        _orderCommand = orderCommand;
        _orderItemCommand = orderItemCommand;
        //_variantQuery = variantQuery;
        //_productQuery = productQuery;
        _orderQuery = orderQuery;
        _userQuery = userQuery;
        _unitOfWork = unitOfWork;
        _shopSettings = shopSettings.Value;
    }

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    //public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    //{
    //    // Prüfe ob AdminOrderCustomerId Claim vorhanden (Admin bestellt für Kunden)
    //    var adminOrderCustomerId = _currentUserService.GetClaim("AdminOrderCustomerId");
    //    Guid userId;
    //    string? adminName = null;
    //    string? customerDisplayName = null;

    //    if (!string.IsNullOrEmpty(adminOrderCustomerId) && Guid.TryParse(adminOrderCustomerId, out var customerId))
    //    {
    //        // Admin bestellt für Kunden
    //        userId = customerId;
    //        adminName = _currentUserService.UserEmail;

    //        // Kundennamen laden
    //        var customer = await _userQuery.GetByIdAsync(userId, cancellationToken);
    //        if (customer != null)
    //        {
    //            customerDisplayName = !string.IsNullOrEmpty(customer.FirstName) || !string.IsNullOrEmpty(customer.LastName)
    //                ? $"{customer.FirstName} {customer.LastName}".Trim()
    //                : customer.Email;
    //        }
    //        else
    //        {
    //            customerDisplayName = userId.ToString();
    //        }

    //        // Login-Prüfung überspringen
    //    }
    //    else
    //    {
    //        // Login-Prüfung
    //        if (_shopSettings.RequireLoginForCheckout && _currentUserService.UserId == null)
    //        {
    //            throw new UnauthorizedException("Login erforderlich für Bestellungen");
    //        }
    //        userId = _currentUserService.UserId ?? Guid.Empty;
    //    }

    //    // Admin-Notiz hinzufügen
    //    string finalNotes = request.Notes;
    //    if (!string.IsNullOrEmpty(adminName) && !string.IsNullOrEmpty(customerDisplayName))
    //    {
    //        var adminNote = $"Auftragsbestellung durch {adminName} für Kunde {customerDisplayName}";
    //        finalNotes = string.IsNullOrEmpty(request.Notes)
    //            ? adminNote
    //            : $"{adminNote}\n\n{request.Notes}";

    //        Console.WriteLine($"AdminNote: {adminNote}");
    //        Console.WriteLine($"FinalNotes: {finalNotes}");
    //    }

    //    if (request.Items == null || !request.Items.Any())
    //    {
    //        throw new ValidationException("Bestellung ist leer");
    //    }

    //    // Gesamtbestand prüfen
    //    foreach (var item in request.Items)
    //    {
    //        var totalStock = await _stockCommand.GetTotalStockForVariantAsync(item.ProductVariantId, cancellationToken);
    //        if (totalStock < item.Quantity)
    //        {
    //            throw new ValidationException($"Nicht genügend Bestand für Variante {item.ProductVariantId}");
    //        }
    //    }

    //    // Bestellung erstellen
    //    var orderNumber = await _orderQuery.GenerateOrderNumberAsync(cancellationToken);
    //    var order = new Order
    //    {
    //        Id = Guid.NewGuid(),
    //        OrderNumber = orderNumber,
    //        UserId = userId,
    //        OrderDate = DateTime.UtcNow,
    //        Status = OrderStatus.Pending,
    //        ShippingAddress = request.ShippingAddress,
    //        PaymentMethod = request.PaymentMethod,
    //        Notes = finalNotes,
    //        CreatedAt = DateTime.UtcNow
    //    };

    //    await _orderCommand.AddAsync(order, cancellationToken);
    //    await _unitOfWork.SaveChangesAsync(cancellationToken);

    //    // Für jeden Artikel: Lager nach Priority abbuchen
    //    var orderItems = new List<OrderItem>();
    //    decimal subtotal = 0;

    //    foreach (var item in request.Items)
    //    {
    //        var variant = await _variantQuery.GetByIdAsync(item.ProductVariantId, cancellationToken);
    //        if (variant == null)
    //        {
    //            throw new NotFoundException(ErrorCode.PRODUCT_VARIANT_NOT_FOUND, $"Variante mit ID {item.ProductVariantId} nicht gefunden");
    //        }

    //        var product = await _productQuery.GetByIdAsync(variant.ProductId, cancellationToken);
    //        if (product == null)
    //        {
    //            throw new NotFoundException(ErrorCode.PRODUCT_NOT_FOUND, $"Produkt mit ID {variant.ProductId} nicht gefunden");
    //        }

    //        // Bestand von Lagern nach Priority abbuchen
    //        var success = await _stockCommand.DeductFromWarehousesByPriorityAsync(
    //            item.ProductVariantId, item.Quantity, cancellationToken);

    //        if (!success)
    //        {
    //            throw new ValidationException($"Fehler beim Abbuchen für Variante {item.ProductVariantId}");
    //        }

    //        var totalPrice = variant.Price * item.Quantity;
    //        subtotal += totalPrice;

    //        var orderItem = new OrderItem
    //        {
    //            Id = Guid.NewGuid(),
    //            OrderId = order.Id,
    //            ProductId = product.Id,
    //            ProductVariantId = item.ProductVariantId,
    //            ProductName = product.Name,
    //            VariantSize = variant.Size,
    //            Sku = variant.Sku,
    //            Quantity = item.Quantity,
    //            UnitPrice = variant.Price,
    //            TotalPrice = totalPrice
    //        };

    //        orderItems.Add(orderItem);
    //    }

    //    // Order berechnen
    //    order.Subtotal = subtotal;
    //    order.ShippingCost = 0;
    //    order.Tax = subtotal * 0.081m;
    //    order.Total = subtotal + order.ShippingCost + order.Tax;

    //    await _orderItemCommand.AddRangeAsync(orderItems, cancellationToken);
    //    await _unitOfWork.SaveChangesAsync(cancellationToken);

    //    return order.Id;
    //}
}