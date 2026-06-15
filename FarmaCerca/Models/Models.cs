using System;

namespace FarmaCerca.Models
{
    public enum StockEstado
    {
        Rojo = 0,       // Sin Stock
        Amarillo = 1,   // Últimas unidades
        Verde = 2       // Disponible
    }

    public enum ReservaEstado
    {
        Pendiente,
        Aceptada,
        Retirada,
        Rechazada
    }

    public class Medicamento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Laboratorio { get; set; }
        public StockEstado EstadoStock { get; set; }
    }

    public class Paciente
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
    }

    public class Reserva
    {
        public int Id { get; set; }
        public int MedicamentoId { get; set; }
        public Medicamento Medicamento { get; set; }
        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }
        public string RutaRecetaImagen { get; set; }
        public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
        public ReservaEstado Estado { get; set; } = ReservaEstado.Pendiente;
    }
}
