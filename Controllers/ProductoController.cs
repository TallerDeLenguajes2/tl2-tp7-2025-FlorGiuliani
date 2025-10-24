using Microsoft.AspNetCore.Mvc;

namespace tl2_tp7_2025_FlorGiuliani.Controllers;

[ApiController]
[Route("[controller]")]

public class ProductosController : ControllerBase
{
    private ProductoRepository productoRepository;
    public ProductosController()
    {
        productoRepository = new ProductoRepository();
    }
    //A partir de aquí van todos los Action Methods (Get, Post,etc.)

    [HttpPost("AltaProducto")]
    public ActionResult<string> AltaProducto(Producto nuevoProducto)
    {
        productoRepository.Alta(nuevoProducto);
        return Ok("Producto dado de alta exitosamente");
    }
}

