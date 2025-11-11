using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
namespace Strategy
{
    public class EnvioRetiro : IEnvioStrategy
    {
        public string Nombre => "Retiro en local";
        public decimal CalcularCosto(Pedido pedido)
        {

            return 0m; //Sin costo, m es un numero decimal
        }
    }
}
