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
    public void Size_BeforeCutoff_KeepsHorizontalFirst()
    {
        var created = DisplayNames.VerticalFirstSinceUtc.AddMinutes(-1);
        DisplayNames.VerticalFirst(created).Should().BeFalse();
        DisplayNames.Size(widthCm: 64, heightCm: 16, depthCm: 5).Should().Be("64 × 16 × 5 cm");
    }

    [Fact]
    public void Size_AfterCutoff_ShowsVerticalThenHorizontalThenDepth()
    {
        DisplayNames.VerticalFirst(DisplayNames.VerticalFirstSinceUtc).Should().BeTrue();
        DisplayNames.Size(widthCm: 16, heightCm: 64, depthCm: 5, verticalFirst: true).Should().Be("64 × 16 × 5 cm");
    }
}
