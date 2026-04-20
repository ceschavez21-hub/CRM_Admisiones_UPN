using System;

namespace CRM_Admisiones_UPN.Models
{
    // Clase Abstracta: Sirve como plantilla para Asesor y Supervisor
    public abstract class Usuario
    {
        // Propiedades públicas (Encapsulamiento básico)
        public string Dni { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }

        // Propiedad privada: Solo la clase Usuario la conoce
        private string Password { get; set; }

        // Constructor
        public Usuario(string dni, string nombre, string correo, string password)
        {
            Dni = dni;
            Nombre = nombre;
            Correo = correo;
            Password = password;
        }

        // Método abstracto: Obliga a las clases hijas a implementarlo (Polimorfismo)
        public abstract string ObtenerRol();

        // Método para validar la contraseña internamente
        public bool ValidarLogin(string passwordIngresada)
        {
            return Password == passwordIngresada;
        }
    }
}