using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CatalogApi.Models;
using CatalogApi.Services;

namespace CatalogApi.Controllers
{
    [Route("products")]
    [ApiController]
    public class ProductController(IProductService products)  : ControllerBase
    {
        [HttpGet]
        public ActionResult<IReadOnlyList<Product>> GetAll() => Ok(products.GetAll());

        [HttpGet("{id:int}")]
        public ActionResult<Product> GetById(int id)
        {
            var product = products.GetById(id);
            return product is null ? NotFound() : Ok(product);
        }
    }
}
