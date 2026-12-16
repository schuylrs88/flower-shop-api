using Microsoft.AspNetCore.Mvc;
using PracticeApi.Contracts;
using PracticeApi.Services;

namespace PracticeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Ok(_service.GetAll());

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _service.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create([FromBody] CreateProductRequest req)
    {
        var product = _service.Create(req);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Product> Update(int id, [FromBody] UpdateProductRequest req)
    {
        var product = _service.Update(id, req);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        return _service.Delete(id) ? NoContent() : NotFound();
    }

    // покупка
    [HttpPost("{id:int}/buy")]
    public ActionResult<Product> Buy(int id, [FromBody] BuyProductRequest req)
    {
        var (product, error, conflict) = _service.Buy(id, req.Quantity);

        if (error is not null && conflict) return Conflict(error);
        if (error is not null) return BadRequest(error);
        if (product is null) return NotFound();

        return Ok(product);
    }

    // статистика
    [HttpGet("stats")]
    public ActionResult<ProductStats> GetStats() => Ok(_service.GetStats());
}