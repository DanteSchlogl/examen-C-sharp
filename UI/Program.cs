using System;
using DomainModel;
using BLL;

namespace UI
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== INICIANDO SISTEMA DE EXCHANGE ===\n");

            // 1. Instanciamos nuestro servicio (La BLL)
            var exchange = new ExchangeService();

            // 2. Setup: Creamos las cuentas de prueba
            var miCajaAhorro = new CajaDeAhorro { CBU = "11112222", CUIT = "20-12345678-9" };
            var cajaAhorroAmigo = new CajaDeAhorro { CBU = "33334444", CUIT = "20-87654321-0" };

            var miWallet = new WalletBtc { Direccion = "1A1zP1eP5QGefi2DMPTfTL5SLmv7DivfNa" };
            var walletAmigo = new WalletBtc { Direccion = "bc1qxy2kgdygjrsqtzq2n0yrf2493p83kkfjhx0wlh" };

            try
            {
                // --- CASOS DE PRUEBA EXIGIDOS POR EL PARCIAL ---

                Console.WriteLine(">> 1. Depósito en Cajas en $");
                exchange.RealizarDeposito(miCajaAhorro, 100000m);
                Console.WriteLine($"Saldo Mi CA: ${miCajaAhorro.Saldo}");

                Console.WriteLine("\n>> 2. Transferencia hacia otra cuenta en $");
                exchange.Transferir(miCajaAhorro, cajaAhorroAmigo, 20000m);
                Console.WriteLine($"Saldo Mi CA: ${miCajaAhorro.Saldo} | Saldo Amigo CA: ${cajaAhorroAmigo.Saldo}");

                Console.WriteLine("\n>> 3. Conversión para las cajas en $ hacia BTC");
                // Convertimos 60.000 pesos (Debería darnos 0.001 BTC según nuestra tasa de 60M)
                exchange.ConvertirPesosABtc(miCajaAhorro, miWallet, 60000m);
                Console.WriteLine($"Saldo Mi CA: ${miCajaAhorro.Saldo} | Saldo Mi Wallet: {miWallet.Saldo} BTC");

                Console.WriteLine("\n>> 4. Depósito en BTC");
                exchange.RealizarDeposito(miWallet, 0.5m);
                Console.WriteLine($"Saldo Mi Wallet: {miWallet.Saldo} BTC");

                Console.WriteLine("\n>> 5. Transferencia hacia otra cuenta BTC");
                exchange.Transferir(miWallet, walletAmigo, 0.1m);
                Console.WriteLine($"Saldo Mi Wallet: {miWallet.Saldo} BTC | Saldo Amigo Wallet: {walletAmigo.Saldo} BTC");

                Console.WriteLine("\n>> 6. Conversión desde BTC a $");
                // Convertimos 0.2 BTC (Debería darnos 12.000.000 pesos)
                exchange.ConvertirBtcAPesos(miWallet, miCajaAhorro, 0.2m);
                Console.WriteLine($"Saldo Mi CA: ${miCajaAhorro.Saldo} | Saldo Mi Wallet: {miWallet.Saldo} BTC");

                Console.WriteLine("\n=== TODAS LAS PRUEBAS PASARON EXITOSAMENTE ===");
            }
            catch (Exception ex)
            {
                // Si alguna validación de las que hicimos (ej: saldo insuficiente) falla, cae acá
                Console.WriteLine($"\n[ERROR] {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
