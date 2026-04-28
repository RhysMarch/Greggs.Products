using System.Linq;
using Xunit;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Greggs.Products.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    private readonly ProductController _controller;

    public ProductControllerTests()
    {
        var dataAccess = new ProductAccess();
        var currencyService = new CurrencyConversionService();
        _controller = new ProductController(
            NullLogger<ProductController>.Instance, dataAccess, currencyService);
    }

    [Fact]
    public void Get_ShouldReturnProducts()
    {
        var result = _controller.Get();
        Assert.NotEmpty(result);
    }

    [Fact]
    public void Get_ShouldReturnSausageRoll()
    {
        var result = _controller.Get();
        Assert.Contains(result, p => p.Name == "Sausage Roll");
    }

    [Fact]
    public void Get_ShouldReturnCorrectNumberOfProducts()
    {
        var result = _controller.Get(pageSize: 2);
        Assert.Equal(2, result.Count());
    }
}