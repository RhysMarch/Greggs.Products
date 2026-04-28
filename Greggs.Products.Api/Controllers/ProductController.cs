using System.Collections.Generic;
using Greggs.Products.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Greggs.Products.Api.DataAccess;

namespace Greggs.Products.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductController : ControllerBase
{
    
    private readonly ILogger<ProductController> _logger;
    private readonly IDataAccess<Product> _productDataAccess;
    
    public ProductController(ILogger<ProductController> logger, IDataAccess<Product>  productDataAccess)
    {
        _logger = logger;
        _productDataAccess = productDataAccess;
    }

    [HttpGet]
    public IEnumerable<Product> Get(int pageStart = 0, int pageSize = 5)
    {
        return _productDataAccess.List(pageStart, pageSize);
    }
}