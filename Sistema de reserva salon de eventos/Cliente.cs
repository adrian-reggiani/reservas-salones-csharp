using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_de_reserva_salon_de_eventos
{
    public class Cliente : Persona
    {
        private int numeroCliente;

        public Cliente(string nombre, string apellido, int dni, Direccion direccion, int numeroCliente)
            : base(nombre, apellido, dni, direccion)
        {
            this.numeroCliente = numeroCliente;
        }

        public string getDatos()
        {
            return base.getDatos() + $"\nNúmero de Cliente: {numeroCliente}";
        }
        
    }
}
