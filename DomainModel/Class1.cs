using System;

namespace DomainModel
{
    // CLASE BASE PARA LAS ENTIDADES DEL MODELO DE DOMINIO
    public abstract class Cuenta
    {
        public decimal Saldo { get; protected set; }

        // Agregamos la propiedad abstracta para aplicar polimorfismo
        public abstract string Identificador { get; }

        public void Depositar(decimal cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("El monto debe ser mayor a cero.");
            Saldo += cantidad;
        }

        public void Debitar(decimal cantidad)
        {
            if (cantidad <= 0) throw new ArgumentException("El monto debe ser mayor a cero.");
            if (cantidad > Saldo) throw new InvalidOperationException("Saldo insuficiente");

            Saldo -= cantidad;
        }
    }

    // Caja de ahorro (pesos)
    public class CajaDeAhorro : Cuenta
    {
        public decimal Interes { get; set; }
        public string CBU { get; set; }
        public string CUIT { get; set; }

        // Le decimos a la clase base que su identificador es el CBU
        public override string Identificador => CBU;
    }

    // Wallet BTC
    public class WalletBtc : Cuenta
    {
        public string Direccion { get; set; }

        // Le decimos a la clase base que su identificador es la Dirección
        public override string Identificador => Direccion;
    }

    // Transacción
    public class Transaccion
    {
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string? TipoDeOperacion { get; set; }
        public string? CuentaOrigen { get; set; }
        public string? CuentaDestino { get; set; }
        public decimal Monto { get; set; }
    }
}