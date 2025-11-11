using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Strategy
{
    public class EnvioCorreo : IEnvioStrategy
    {
        public string Nombre => "Correo";

        public decimal CalcularCosto(Pedido pedido)
        {
            //CALCULA el COSTO MÍNIMO vs PORCENTAJE (lo que sea MAYOR)
            var costo = Math.Max(2500m, pedido.Productos.Sum(i => i.Total) * 0.06m); //por cada producto, toma su propiedad Total
            //REDONDEA a 2 decimales (para centavos)
            return decimal.Round(costo,2);
        }
    }
}
