using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_de_reserva_salon_de_eventos
{
    public class Direccion
    {
        private string calle;
        private int numero;
        private string localidad;
        private string provincia;
        private int codigoPostal;


        public Direccion(string calle, int numero, string localidad, string provincia, int codigoPostal)
        {
            this.calle = calle;
            this.numero = numero;
            this.localidad = localidad;
            this.provincia = provincia;
            this.codigoPostal = codigoPostal;
        }

        public string getDireccion()
        {
            return $"{calle} {numero}, {localidad}, {provincia}, CP: {codigoPostal}";
        }
    }
}
