using Builder;
using Models;
using Repositories;
using SimulacroSolucionm.Services;
using System;
using Repository;
using System.Text;
using Services;

namespace SimulacroSolucionm.Controllers
{
    public class CheckoutFacade
    {
        private readonly IPedidoBuilder _builder;
        private readonly StrategyFactory _factory;
        private readonly PedidoService _service;
        private readonly IRepositorio<Pedido> _repo;

        public CheckoutFacade(IPedidoBuilder builder, StrategyFactory factory, PedidoService service, IRepositorio<Pedido> repo)
        {
            _builder = builder;
            _factory = factory;
            _service = service;
            _repo = repo;
            _builder.Reset();
        }

        public void SetDatosCliente(string nombre, string direccion)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio");
            if (string.IsNullOrWhiteSpace(direccion)) throw new ArgumentException("La dirección es obligatoria");
            _builder.SetCliente(nombre, direccion);
        }

        public void AgregarProducto(string nombre, decimal precio, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre de producto obligatorio");
            if (precio < 0) throw new ArgumentException("Precio inválido");
            if (cantidad <= 0) throw new ArgumentException("Cantidad inválida");
            _builder.AddProducto(nombre, precio, cantidad);
        }

        public void SeleccionarEnvio(string alias)
        {
            var estrategia = _factory.FromAlias(alias);
            _builder.SetEnvio(estrategia);
        }

        public void ConfirmarPedido()
        {
            var pedido = _builder.Build();
            _service.Confirmar(pedido);
            _repo.Guardar(pedido);
        }

        public void Reset() => _builder.Reset();
        public string ObtenerResumen()
        {
            return "=== RESUMEN DEL PEDIDO ===\nUsa la opción 5 para confirmar y ver detalles completos";
        }
    }
}