
using Strategy;
using System;

namespace Services
{
    public class StrategyFactory
    {
        private readonly EnvioMoto _moto;
        private readonly EnvioCorreo _correo;
        private readonly EnvioRetiro _retiro;

        public StrategyFactory(EnvioMoto moto, EnvioCorreo correo, EnvioRetiro retiro)
        {
            _moto = moto; _correo = correo; _retiro = retiro;
        }

        public IEnvioStrategy FromAlias(string alias)
        {
           
            switch (alias.ToLower())
            {
                case "moto":
                    return _moto;
                case "correo":
                    return _correo;
                case "retiro":
                    return _retiro;
                default:
                    throw new ArgumentException("Tipo de envío no reconocido. Usá: moto | correo | retiro");
            }
        }
    }
}

