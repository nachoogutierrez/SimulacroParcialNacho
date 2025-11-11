using Models;
using Observers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observers
{
    public class LogisticaObserver : IPedidoObserver
    {
        public void OnPedidoConfirmado(Pedido pedido)
        {
            Console.WriteLine("[Logística] Nuevo pedido confirmado. Preparar packing list:");
            foreach (var it in pedido.Productos)
                Console.WriteLine($" - {it.Cantidad} x {it.Nombre} (${it.Precio} c/u)");
            Console.WriteLine($" Envío: {pedido.EnvioNombre} | Total: ${pedido.Total}");
        }
    }
}