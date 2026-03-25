using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PedidoOnlineApi.Data;
using PedidoOnlineApi.Models;

namespace PedidoOnlineApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoController : ControllerBase
    {
        //private static readonly List<Pedido> pedidos = PedidoData.pedidos;
        private readonly PedidosDbcontext _context;

        //saca la info de la base de datos
        public PedidoController(PedidosDbcontext context)
        {
            _context = context;
        }

        [HttpGet]

        public ActionResult GetPedidos()
        {

            var pedidos = _context.Pedidos;
            return Ok(pedidos);

        }
       /* [HttpGet("{id}")]
        // se le pone de esta forma para comenzar a chambear ActionResult<Pedido> y luego sigue la misma estructura
        public ActionResult<Pedido> GetPedidos(int id)
        {
            var Pedido = pedidos.FirstOrDefault(p => p.Id == id);
            if (Pedido == null)
            {
                return NoContent();
            }
            return Ok(Pedido);

        }
        [HttpPost]
        public ActionResult<Pedido> PostPedidos(Pedido pedido)
        {
            if (string.IsNullOrWhiteSpace(pedido.NombreCliente))
            {
                return BadRequest("El nombre de cliente");
            }
            if (string.IsNullOrWhiteSpace(pedido.Telefono))
            {
                return BadRequest("El telefono de cliente");
            }
            if (string.IsNullOrWhiteSpace(pedido.Direccion))
            {
                return BadRequest("la dirreccion de cliente");
            }
            if (string.IsNullOrWhiteSpace(pedido.Detalle))
            {
                return BadRequest("El detalle de cliente");
            }
            if (pedido.Total < 0)
            {
                return BadRequest("El total debe ser mayor a 0");
            }
            pedidos.Add(pedido);
            //verifica si la creacion del pedido 
            return CreatedAtAction(nameof(PostPedidos), new { id = pedido.Id }, pedido);


        }
        [HttpPut("{id}")]
        public ActionResult<Pedido> PutPedidos(int id, Pedido pedido)
        {
            var pedidoObj = pedidos.FirstOrDefault(p => p.Id == id);
            if (pedidoObj == null)
                return NotFound($"No se encontró el pedido con Id {id}");

            //validar los mismos campos que en el POST
            if (string.IsNullOrWhiteSpace(pedido.NombreCliente))
                return BadRequest("El nombre del cliente es obligatorio");

            if (string.IsNullOrWhiteSpace(pedido.Telefono))
                return BadRequest("El telefono del cliente es obligatorio");

            if (string.IsNullOrWhiteSpace(pedido.Direccion))
                return BadRequest("La dirección del cliente es obligatoria");

            if (string.IsNullOrWhiteSpace(pedido.Detalle))
                return BadRequest("El detalle del pedido es obligatorio");

            if (pedido.Total < 0)
                return BadRequest("El total debe ser mayor a 0");


            bool nombreDuplicado = pedidos.Any(p => p.NombreCliente.ToLower() == pedido.NombreCliente.ToLower()
                                                 && p.Id != id);
            if (nombreDuplicado)
                return Conflict($"Ya existe un pedido con el nombre '{pedido.NombreCliente}'");


            pedidoObj.NombreCliente = pedido.NombreCliente;
            pedidoObj.Telefono = pedido.Telefono;
            pedidoObj.Direccion = pedido.Direccion;
            pedidoObj.Detalle = pedido.Detalle;
            pedidoObj.Total = pedido.Total;
            pedidoObj.Estado = pedido.Estado;

            return Ok(pedidoObj);

        }
        [HttpDelete("{id}")]

        public ActionResult<Pedido> DeleatePedidos(int id)
        {
            var pedido = pedidos.FirstOrDefault(p => p.Id == id);
            pedidos.Remove(pedido);
            return Ok(pedido);

        }*/
    }
}
