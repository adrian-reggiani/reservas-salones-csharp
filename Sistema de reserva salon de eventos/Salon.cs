using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_de_reserva_salon_de_eventos
{
    public class Salon
    {
        private string nombre;
        private Direccion direccion;
        
        public Salon(string nombre, Direccion direccion)
        {
            this.nombre = nombre;
            this.direccion = direccion;
        }

        public string getSalon()
        {
            return $"Nombre del Salón: {nombre}\n" +
                   $"Dirección: {direccion.getDireccion()}";
        }
    }
}
