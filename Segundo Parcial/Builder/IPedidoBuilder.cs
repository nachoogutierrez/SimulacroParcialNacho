using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using Strategy;
namespace Builder
{
    public interface IPedidoBuilder
    {
        void Reset();    // Limpia el builder
        void SetCliente(string nombre, string direccion);
        void AddProducto(string nombre, decimal precio, int cantidad);
        void SetEnvio(IEnvioStrategy strategy);
        Pedido Build();  //Devuelve el pedido final
    }
}
