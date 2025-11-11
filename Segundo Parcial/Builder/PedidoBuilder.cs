using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using Strategy;
namespace Builder
{
    //CREA EL PEDIDO
    public class PedidoBuilder : IPedidoBuilder  //Herdeda clases :
    {
        private Pedido _pedido = new Pedido();
        private IEnvioStrategy _envio;

        public void Reset()
        {
            //  RESET: "Empezar de cero" con un nuevo pedido
            // - Crea un NUEVO objeto Pedido vacío
            // - Limpia cualquier pedido anterior que estuviera construyendo
            // - Listo para construir un pedido nuevo desde cero
            _pedido = new Pedido();

            // Limpia la estrategia de envío anterior
            // - Pone _envio a null (sin valor)
            // - Para que no quede la estrategia del pedido anterior
            _envio = null;
        }
        public void SetCliente(string nombre, string direccion)
        {
            _pedido.ClienteNombre = nombre.Trim();  //saca los espacios en blanco
            _pedido.Direccion=direccion.Trim();
        }

        public void AddProducto(string nombre, decimal precio, int cantidad)
        {
            _pedido.Productos.Add(new Producto { Nombre = nombre.Trim() , Precio = precio, Cantidad = cantidad });
        }

        public void SetEnvio(IEnvioStrategy strategy)
        {
            //Guarda la estrategia de envío en una variable privada
            // - _envio es una variable INTERNA del builder
            // - La guardamos por si necesitamos usarla después en el Build()
            _envio = strategy; //_para usar clases privadas

            //  Asigna el NOMBRE de la estrategia al pedido
            // - strategy.Nombre obtiene el nombre ("Moto", "Correo", "Retiro")
            // - _pedido.EnvioNombre guarda ese nombre en el pedido
            // - Ejemplo: Si strategy es MotoStrategy, guarda "Moto"
            _pedido.EnvioNombre = strategy.Nombre;
        }
        public Pedido Build()
        {
            if (_pedido.Productos.Count == 0) throw new InvalidOperationException("El pedido no tiene productos.");
            if (string.IsNullOrWhiteSpace(_pedido.ClienteNombre)) throw new InvalidOperationException("Falta el nombre del cliente.");
            if (string.IsNullOrWhiteSpace(_pedido.Direccion)) throw new InvalidOperationException("Falta la dirección.");
            if (_envio is null) throw new InvalidOperationException("No se seleccionó un tipo de envío.");

            _pedido.Subtotal = _pedido.Productos.Sum(p => p.Total);
            _pedido.CostoEnvio = _envio.CalcularCosto(_pedido);
            _pedido.Total = _pedido.Subtotal + _pedido.CostoEnvio;

            return _pedido;
        }



    }
}
