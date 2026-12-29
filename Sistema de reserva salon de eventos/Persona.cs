using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_de_reserva_salon_de_eventos
{
    public class Persona
    {
        private string nombre;
        private string apellido;
        private int dni;
        private Direccion direccion;

        public Persona(string nombre, string apellido, int dni, Direccion direccion)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.dni = dni;
            this.direccion = direccion;
        }

        public string getDatos()
        {
            return $"Nombre: {nombre} {apellido}\n" +
               $"DNI: {dni}\n" +
               $"Dirección: {direccion.getDireccion()}";
        }
    }
}
