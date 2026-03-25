using Microsoft.EntityFrameworkCore;
using PedidoOnlineApi.Models;

namespace PedidoOnlineApi.Data
{
    public class PedidosDbcontext:DbContext 
    {
        //Crear Conexion
        //como hacer una inyeccion de dependencias
        //Data sets
        public PedidosDbcontext(DbContextOptions<PedidosDbcontext> options):base(options)
        {
        
        }
        public DbSet<Pedido> Pedidos { get; set; }

    }
}
