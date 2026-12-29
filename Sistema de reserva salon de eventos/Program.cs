using System;

namespace Sistema_de_reserva_salon_de_eventos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Dirección del cliente
            Direccion direccionCliente = new Direccion(
                "Lamadrid",
                1250,
                "Diamante",
                "Entre Ríos",
                3105);

            // Dirección del operador
            Direccion direccionOperador = new Direccion(
                "San Martín",
                620,
                "Diamante",
                "Entre Ríos",
                3105);

            // Dirección del salón
            Direccion direccionSalon = new Direccion(
                "Gral. Dr. Pascual Echagüe",
                350,
                "Diamante",
                "Entre Ríos",
                3105);

            // Cliente
            Cliente cliente = new Cliente(
                "Mariano",
                "Soltis",
                28155210,
                direccionCliente,
                10544);

            // Operador
            Operador operador = new Operador(
                "Sofía",
                "Prida",
                31174922,
                direccionOperador);

            // Salón
            Salon salon = new Salon(
                "Peirano",
                direccionSalon);

            // Reserva
            Reserva reserva = new Reserva(
                new DateTime(DateTime.Now.Year, 10, 10), // Fecha acuerdo
                new DateTime(DateTime.Now.Year, 10, 10), // Fecha reserva
                400,
                cliente,
                operador,
                salon);

            // Reporte
            Console.WriteLine(reserva.getReserva());

            Console.ReadKey();
        }
    }
}