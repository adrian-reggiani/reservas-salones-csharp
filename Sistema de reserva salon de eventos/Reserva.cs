using System;
using System.Collections.Generic;
using System.Text;

namespace Sistema_de_reserva_salon_de_eventos
{
    public class Reserva
    {
        private DateTime fechaAcuerdo;
        private DateTime fechaReserva;
        private double monto;
        private Cliente cliente;
        private Operador operador;
        private Salon salon;    

        public Reserva(DateTime fechaAcuerdo, DateTime fechaReserva, double monto, Cliente cliente, Operador operador, Salon salon)
        {
            this.fechaAcuerdo = fechaAcuerdo;
            this.fechaReserva = fechaReserva;
            this.monto = monto;
            this.cliente = cliente;
            this.operador = operador;
            this.salon = salon;
        }

        public string getReserva()
        {
            return $"Cliente:\n{cliente.getDatos()}\n" +
                    "----------------------------------------\n\n" +
                    $"Monto: {monto:C}\n\n" +
                    $"Fecha de Acuerdo: {fechaAcuerdo.ToShortDateString()}\n" +
                    $"Fecha de Reserva: {fechaReserva.ToShortDateString()}\n" +
                   "----------------------------------------\n\n" +
                    $"Salón:\n{salon.getSalon()}\n" +
                    "----------------------------------------\n\n" +
                    $"Operador:\n{operador.getDatos()}";
        }
    }


}
