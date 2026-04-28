using System.Linq;
using Xunit;
using Greggs.Products.Api.Controllers;
using Greggs.Products.Api.DataAccess;
using Microsoft.Extensions.Logging.Abstractions;

namespace Greggs.Products.UnitTests;

public class ProductControllerTests
{
    [Fact]
    public void Get_ShouldReturnProducts()
    {
        var dataAccess = new ProductAccess();
        
        var controller = new ProductController(
            NullLogger<ProductController>.Instance, dataAccess);

        var result = controller.Get();

        Assert.NotEmpty(result);
    }

    [Fact]
    public void Get_ShouldReturnSausageRoll()
    {
        var dataAccess = new ProductAccess();
        var controller = new ProductController(
            NullLogger<ProductController>.Instance, dataAccess);

        var result = controller.Get();

        Assert.Contains(result, p => p.Name == "Sausage Roll");
    }

    [Fact]
    public void Get_ShouldReturnCorrectNumberOfProducts()
    {
        var dataAccess = new ProductAccess();
        var controller = new ProductController(
            NullLogger<ProductController>.Instance, dataAccess);

        var result = controller.Get(pageSize: 2);

        Assert.Equal(2, result.Count());
    }
}