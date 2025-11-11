using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strategy
{
    public interface IEnvioStrategy
    {
        string Nombre { get; } //Como se llama el envio ?? Moto? Correo? Retiro ? 
        decimal CalcularCosto(Pedido pedido); //Calcula lo que selecciono el usuario
    }
}
