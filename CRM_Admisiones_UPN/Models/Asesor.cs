using System;

namespace CRM_Admisiones_UPN.Models
{
    // La clase Asesor HEREDA de Usuario (usando los dos puntos :)
    public class Asesor : Usuario
    {
        // Propiedad específica solo para el Asesor
        public int MetaMensualMatriculas { get; set; }

        // El constructor llama al constructor base (el de Usuario) usando 'base'
        public Asesor(string dni, string nombre, string correo, string password, int meta)
            : base(dni, nombre, correo, password)
        {
            MetaMensualMatriculas = meta;
        }

        // Implementación obligatoria del método abstracto
        public override string ObtenerRol()
        {
            return "Asesor de Admisión";
        }
    }
}