using System;

namespace CRM_Admisiones_UPN.Models
{
    public enum Tipificacion
    {
        Nuevo,
        Interesado,
        Evaluando,
        NoInteresado,
        VolverALlamar,
        Matriculado
    }

    public class Prospecto
    {
        public string Dni { get; private set; }
        public string Nombres { get; private set; }
        public string Apellidos { get; private set; }
        public Tipificacion Estado { get; private set; }
        public DateTime? FechaSeguimiento { get; private set; }

        public Prospecto(string dni, string nombres, string apellidos)
        {
            Dni = dni;
            Nombres = nombres;
            Apellidos = apellidos;
            Estado = Tipificacion.Nuevo;
            FechaSeguimiento = null;
        }

        public void ActualizarEstado(Tipificacion nuevoEstado, int minutosParaLlamar = 0)
        {
            Estado = nuevoEstado;
            if (minutosParaLlamar > 0)
            {
                FechaSeguimiento = DateTime.Now.AddMinutes(minutosParaLlamar);
            }
            else
            {
                FechaSeguimiento = null;
            }
        }

        public string ObtenerTiempoRestante()
        {
            if (!FechaSeguimiento.HasValue) return "---";

            TimeSpan diferencia = FechaSeguimiento.Value - DateTime.Now;

            if (diferencia.TotalSeconds <= 0) return "¡LLAMAR AHORA!";

            return $"{diferencia.Minutes}m {diferencia.Seconds}s";
        }

        // Método para editar datos
        public void EditarDatos(string nuevosNombres, string nuevosApellidos)
        {
            if (!string.IsNullOrWhiteSpace(nuevosNombres))
                Nombres = nuevosNombres;

            if (!string.IsNullOrWhiteSpace(nuevosApellidos))
                Apellidos = nuevosApellidos;
        }
    }
}