using Bunit;
using Bunit.TestDoubles;
using FluentAssertions;
using LedKasa.Siparis.Components.Shared;
using LedKasa.Siparis.Features.Orders;
using LedKasa.Siparis.Features.Orders.Domain;
using LedKasa.Siparis.Security;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;

namespace LedKasa.Siparis.Tests.Components;

public class OrderItemCardTests : TestContext
{
    private readonly TestAuthorizationContext _auth;

    public OrderItemCardTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddMudServices();
        _auth = this.AddTestAuthorization();
    }

    [Fact]
    public void ShouldRenderLabeledMeasureQuantityAndSide()
    {
        var item = new OrderItemDto
        {
            WidthCm = 123,
            HeightCm = 12,
            DepthCm = 5,
            Quantity = 2,
            Side = PanelSide.TekYon,
            ProductName = "CNC LED Kasa",
            Note = "not"
        };

        var cut = RenderComponent<OrderItemCard>(p => p
            .Add(x => x.Item, item)
            .Add(x => x.VerticalFirst, true));

        cut.Markup.Should().Contain("CNC LED Kasa");
        cut.Markup.Should().Contain("Ölçü");
        cut.Markup.Should().Contain("12 × 123 × 5 cm");
        cut.Markup.Should().Contain("Yön");
        cut.Markup.Should().Contain("Tek yön");
        cut.Markup.Should().Contain("Adet");
        cut.Markup.Should().Contain(">2<");
        cut.Markup.Should().Contain("not");
        cut.Markup.Should().NotContain("Tutar");
        cut.Markup.Should().NotContain("Fiyat");
        cut.Markup.Should().NotContain("Ekstra");
        cut.Markup.Should().NotContain(",");
        cut.Markup.Should().Contain("lk-line-preview");
        cut.Markup.Should().NotContain("lk-line-card");
    }

    [Fact]
    public void WhenOpen_ShowsActionsWithoutLock()
    {
        _auth.SetAuthorized("admin");
        _auth.SetPolicies(Policies.OrdersChangeStatus);

        var cut = RenderComponent<OrderItemCard>(p => p
            .Add(x => x.Item, Sample(OrderStatus.Onaylandi, [OrderStatus.Uretimde, OrderStatus.Iptal])));

        cut.Markup.Should().Contain("lk-line-preview");
        cut.Markup.Should().NotContain("lk-line-card");
        cut.Markup.Should().Contain("Rental LED Kabinet");
        cut.Markup.Should().Contain("Üretimde");
        cut.Markup.Should().Contain("İptal");
        cut.Markup.Should().NotContain("Bu kalemin durumu kilitli.");
    }

    [Fact]
    public void WhenLocked_ShowsLockWithoutActions()
    {
        _auth.SetAuthorized("admin");
        _auth.SetPolicies(Policies.OrdersChangeStatus);

        var cut = RenderComponent<OrderItemCard>(p => p
            .Add(x => x.Item, Sample(OrderStatus.TeslimEdildi, [])));

        cut.Markup.Should().Contain("lk-line-preview-lock");
        cut.Markup.Should().Contain("Bu kalemin durumu kilitli.");
        cut.Markup.Should().NotContain("lk-line-preview-actions");
        cut.Markup.Should().NotContain("Üretimde");
        cut.Markup.Should().NotContain("İptal");
    }

    private static OrderItemDto Sample(OrderStatus status, OrderStatus[] next) => new()
    {
        ProductName = "Rental LED Kabinet",
        WidthCm = 33,
        HeightCm = 33,
        DepthCm = 5,
        Quantity = 1,
        Side = PanelSide.TekYon,
        Status = status,
        Note = "33333333",
        AllowedNextStatuses = next
    };
}
