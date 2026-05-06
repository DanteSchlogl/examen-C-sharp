using DomainModel; // Esto es crucial para que conozca a la clase Transaccion
using System;
using System.Collections.Generic;
using System.Transactions;

namespace DAL
{
    // 1. PATRÓN DAO (La Interfaz)
    // Define QUÉ acciones se pueden hacer con la base de datos, pero no CÓMO.
    public interface ITransaccionRepository
    {
        void GuardarTransaccion(Transaccion transaccion);
        List<Transaccion> ObtenerTodas();
    }

    // 2. IMPLEMENTACIÓN (Repositorio en Memoria)
    // Aquí definimos el CÓMO. Guardamos en una lista simulando una base de datos.
    public class TransaccionRepositoryMemory : ITransaccionRepository
    {
        // La lista debe ser STATIC para que los datos no se borren 
        // cada vez que llamamos a esta clase mientras el programa corre.
        private static List<Transaccion> _transacciones = new List<Transaccion>();

        public void GuardarTransaccion(Transaccion transaccion)
        {
            _transacciones.Add(transaccion);
        }

        public List<Transaccion> ObtenerTodas()
        {
            return _transacciones;
        }
    }

    // 3. PATRÓN FACTORY (La Fábrica)
    // Se encarga de instanciar el repositorio correcto. 
    // Si mañana cambias a SQL Server, solo cambias esta línea.
    public static class RepositoryFactory
    {
        public static ITransaccionRepository CrearTransaccionRepository()
        {
            // Devuelve la implementación en memoria que creamos arriba
            return new TransaccionRepositoryMemory();
        }
    }
}
