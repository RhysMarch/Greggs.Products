using Xunit;
using Greggs.Products.Api.Models;
using Greggs.Products.Api.Services;

namespace Greggs.Products.UnitTests;

public class CurrencyConversionServiceTests
{
    private readonly CurrencyConversionService _service = new();

    [Fact]
    public void Convert_ReturnCorrectEuroAmount()
    {
        var result = _service.Convert(1.00m, Currency.EUR);
        Assert.Equal(1.11m, result);
    }

    [Fact]
    public void Convert_ReturnSameAmountForGbp()
    {
        var result = _service.Convert(1.00m, Currency.GBP);
        Assert.Equal(1.00m, result);
    }

    [Fact]
    public void Convert_ReturnCorrectEuroAmountForDifferentPrice()
    {
        var result = _service.Convert(2.00m, Currency.EUR);
        Assert.Equal(2.22m, result);
    }
}