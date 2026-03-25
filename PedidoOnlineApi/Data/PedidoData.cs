using PedidoOnlineApi.Models;

namespace PedidoOnlineApi.Data
{
    public class PedidoData
    {
        public static List<Pedido> pedidos = new List<Pedido>()
        {
            new Pedido {Id = 1,NombreCliente = "Frans Castro", Direccion = "Calle 1", Telefono = "232323", Detalle = "2 hamburguesas y un refresco", Total = 45, Estado = "Pendiente" },
            new Pedido {Id = 2,NombreCliente = "Alvaro Perales", Direccion = "Calle 4", Telefono = "24323", Detalle = "2 hamburguesas y queque", Total = 30, Estado = "Pendiente" }
        };
    }
}
