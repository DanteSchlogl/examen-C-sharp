using System;
using DomainModel;
using DAL;

namespace BLL
{
    public class ExchangeService
    {
        private readonly ITransaccionRepository _repository;

        // Simulamos una tasa de cambio fija para el ejercicio: 1 BTC = 60,000,000 Pesos
        private readonly decimal _tasaCambioBtcAPesos = 60000000m;

        public ExchangeService()
        {
            // Consumimos la Factory desde la BLL. 
            // La BLL no sabe si guarda en memoria, SQL o un TXT.
            _repository = RepositoryFactory.CrearTransaccionRepository();
        }

        public void RealizarDeposito(Cuenta cuenta, decimal monto)
        {
            cuenta.Depositar(monto);
            RegistrarOperacion("Deposito", cuenta.Identificador, "N/A", monto);
        }

        public void Transferir(Cuenta origen, Cuenta destino, decimal monto)
        {
            // El orden es importante: primero sacamos la plata, luego la ingresamos.
            origen.Debitar(monto);
            destino.Depositar(monto);
            RegistrarOperacion("Transferencia", origen.Identificador, destino.Identificador, monto);
        }

        public void ConvertirPesosABtc(CajaDeAhorro ca, WalletBtc wallet, decimal pesosAConvertir)
        {
            ca.Debitar(pesosAConvertir);

            // Calculamos cuántos BTC corresponden
            decimal btcComprados = pesosAConvertir / _tasaCambioBtcAPesos;

            wallet.Depositar(btcComprados);
            RegistrarOperacion("Conversion $ a BTC", ca.Identificador, wallet.Identificador, pesosAConvertir);
        }

        public void ConvertirBtcAPesos(WalletBtc wallet, CajaDeAhorro ca, decimal btcAConvertir)
        {
            wallet.Debitar(btcAConvertir);

            // Calculamos cuántos Pesos corresponden
            decimal pesosComprados = btcAConvertir * _tasaCambioBtcAPesos;

            ca.Depositar(pesosComprados);
            RegistrarOperacion("Conversion BTC a $", wallet.Identificador, ca.Identificador, btcAConvertir);
        }

        // Método privado (helper) para no repetir estas 6 líneas de código cada vez que hacemos un movimiento
        private void RegistrarOperacion(string tipo, string origen, string destino, decimal monto)
        {
            var tran = new Transaccion
            {
                TipoDeOperacion = tipo,
                CuentaOrigen = origen,
                CuentaDestino = destino,
                Monto = monto
            };

            _repository.GuardarTransaccion(tran);
        }
    }
}
