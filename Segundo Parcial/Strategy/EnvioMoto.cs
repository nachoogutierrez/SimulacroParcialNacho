using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;

namespace Strategy
{
    public class EnvioMoto : IEnvioStrategy
    {
        public string Nombre => "Moto";

        public decimal CalcularCosto(Pedido pedido)
        {
            var baseCost = 1500m;
            var variable = 200m * Math.Max(1, pedido.Productos.Count);
            return baseCost + variable;
        }
    }
}
