using Microsoft.EntityFrameworkCore;
using FarmaCerca.Models;
using System;

namespace FarmaCerca.Data
{
    public class FarmaCercaContext : DbContext
    {
        public FarmaCercaContext(DbContextOptions<FarmaCercaContext> options) : base(options) { }

        public DbSet<Medicamento> Medicamentos { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Inyección de Medicamentos con sus respectivos estados de stock (Semáforo)
            modelBuilder.Entity<Medicamento>().HasData(
                new Medicamento { Id = 1, Nombre = "Ibuprofeno 600mg", Laboratorio = "Bagó", EstadoStock = StockEstado.Verde },
                new Medicamento { Id = 2, Nombre = "Amoxicilina 500mg", Laboratorio = "Roemmers", EstadoStock = StockEstado.Amarillo },
                new Medicamento { Id = 3, Nombre = "Losartán 50mg", Laboratorio = "Gador", EstadoStock = StockEstado.Rojo },
                new Medicamento { Id = 4, Nombre = "Paracetamol 500mg", Laboratorio = "Bayer", EstadoStock = StockEstado.Verde },
                new Medicamento { Id = 5, Nombre = "Clonazepam 2mg", Laboratorio = "Baliarda", EstadoStock = StockEstado.Amarillo }
            );

            // 2. Inyección de Pacientes de prueba
            modelBuilder.Entity<Paciente>().HasData(
                new Paciente { Id = 1, NombreCompleto = "Juan Carlos Pérez", Email = "juan.perez@gmail.com", Telefono = "11-3456-7890" },
                new Paciente { Id = 2, NombreCompleto = "María Esther Rodríguez", Email = "maria.rodriguez@hotmail.com", Telefono = "11-9876-5432" }
            );

            // 3. Inyección de Reservas pendientes de simulación para poblar el Panel del Farmacéutico
            modelBuilder.Entity<Reserva>().HasData(
                new Reserva
                {
                    Id = 1,
                    MedicamentoId = 1, // Ibuprofeno
                    PacienteId = 1,    // Juan Carlos
                    RutaRecetaImagen = "https://farmaciaalberdi.com/wp-content/uploads/2025/05/5512551.jpg", // URL de receta genérica simulada
                    FechaSolicitud = DateTime.UtcNow.AddMinutes(-25),
                    Estado = ReservaEstado.Pendiente
                },
                new Reserva
                {
                    Id = 2,
                    MedicamentoId = 2, // Amoxicilina
                    PacienteId = 2,    // María Esther
                    RutaRecetaImagen = "https://medisol.com.ar/wp-content/uploads/2023/10/medisol-amoxol-500-mg-comprimidos-recubiertos-10.jpg",
                    FechaSolicitud = DateTime.UtcNow.AddMinutes(-5),
                    Estado = ReservaEstado.Pendiente
                }
            );
        }
    }
}