using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_de_reserva_salon_de_eventos
{
    public class Operador : Persona
    {
        public Operador(string nombre, string apellido, int dni, Direccion direccion)
            : base(nombre, apellido, dni, direccion)
        {
        }

        public string getDatos()
        {
            return base.getDatos();
        }
    }
}
