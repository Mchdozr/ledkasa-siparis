using FluentAssertions;
using LedKasa.Siparis.Features.Orders.Domain;

namespace LedKasa.Siparis.Tests.Domain;

public class DisplayNamesTests
{
    [Fact]
    public void Place_ShouldNotThrow_ForUnknownValue()
    {
        DisplayNames.Place(default).Should().Be("—");
        DisplayNames.Place((DeliveryPlace)99).Should().Be("—");
    }

    [Fact]
    public void Status_ShouldNotThrow_ForUnknownValue()
    {
        DisplayNames.Status(default).Should().Be("—");
        DisplayNames.Status((OrderStatus)99).Should().Be("—");
    }

    [Fact]
    public void Status_ShouldMapIptal()
    {
        DisplayNames.Status(OrderStatus.Iptal).Should().Be("İptal");
    }

    [Fact]
    public void Size_ShowsVerticalThenHorizontalThenDepth()
    {
        DisplayNames.Size(widthCm: 2222, heightCm: 3333, depthCm: 1111).Should().Be("3333 dikey × 2222 yatay × 1111 derinlik cm");
    }
}
