using System;
using System.Collections.Generic;
using System.Linq;
using CRM_Admisiones_UPN.Models;

namespace CRM_Admisiones_UPN
{
    class Program
    {
        static List<Prospecto> listaProspectos = new List<Prospecto>();
        static List<Asesor> listaAsesores = new List<Asesor>();
        static Asesor asesorActual = null;

        static void Main(string[] args)
        {
            // Datos de prueba
            listaProspectos.Add(new Prospecto("77889900", "Carlos", "Ruiz"));
            listaProspectos.Add(new Prospecto("11223344", "Maria", "Lopez"));

            // Creamos los asesores usando tu constructor heredado
            listaAsesores.Add(new Asesor("76665603", "Cesar Chavez", "cesar@upn.pe", "upn123", 20));
            listaAsesores.Add(new Asesor("00000000", "Admin Principal", "admin@upn.pe", "admin2026", 50));

            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("    SISTEMA DE ADMISIONES UPN - LOGIN   ");
            Console.WriteLine("========================================");

            int intentos = 0;
            bool accesoConcedido = false;

            while (intentos < 3 && !accesoConcedido)
            {
                Console.Write("Correo electrónico: ");
                string inputCorreo = Console.ReadLine();

                Console.Write("Contraseña: ");
                string inputPassword = Console.ReadLine();

                // 1. Primero buscamos si existe algún asesor con ese correo
                var posibleAsesor = listaAsesores.FirstOrDefault(a => a.Correo == inputCorreo);

                // 2. Si lo encuentra, usamos tu método ValidarLogin para comprobar la contraseña de forma segura
                if (posibleAsesor != null && posibleAsesor.ValidarLogin(inputPassword))
                {
                    asesorActual = posibleAsesor;
                    accesoConcedido = true;
                }
                else
                {
                    intentos++;
                    Console.WriteLine($"\n[!] Credenciales incorrectas. Intento {intentos} de 3.\n");
                }
            }

            if (!accesoConcedido)
            {
                Console.WriteLine("=========================================================");
                Console.WriteLine(" ERROR CRÍTICO: CUENTA BLOQUEADA POR SEGURIDAD (RF03).");
                Console.WriteLine(" Ha superado los 3 intentos fallidos permitidos.");
                Console.WriteLine("=========================================================");
                Console.ReadLine();
                return;
            }

            bool sistemaActivo = true;

            while (sistemaActivo)
            {
                Console.Clear();
                Console.WriteLine("=========================================================================");
                Console.WriteLine($"      DASHBOARD CRM UPN - {asesorActual.ObtenerRol().ToUpper()}: {asesorActual.Nombre.ToUpper()}");
                Console.WriteLine("=========================================================================");
                Console.WriteLine("DNI\t\tNOMBRE COMPLETO\t\tESTADO\t\tPROXIMA LLAMADA");
                Console.WriteLine("-------------------------------------------------------------------------");

                foreach (var p in listaProspectos)
                {
                    Console.WriteLine($"{p.Dni}\t{p.Nombres} {p.Apellidos}\t\t{p.Estado}\t{p.ObtenerTiempoRestante()}");
                }
                Console.WriteLine("=========================================================================\n");

                Console.WriteLine("OPCIONES:");
                Console.WriteLine("1. Registrar nuevo postulante");
                Console.WriteLine("2. Registrar llamada a un postulante");
                Console.WriteLine("3. Actualizar Dashboard (Refrescar tiempos)");
                Console.WriteLine("4. Editar datos de un postulante");
                Console.WriteLine("5. Eliminar un postulante");
                Console.WriteLine("6. Salir");
                Console.Write("\nSeleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1": RegistrarNuevo(); break;
                    case "2": RegistrarLlamada(); break;
                    case "3": break;
                    case "4": EditarProspecto(); break;
                    case "5": EliminarProspecto(); break;
                    case "6": sistemaActivo = false; break;
                }
            }
        }

        static void RegistrarNuevo()
        {
            Console.Write("\nIngrese DNI: ");
            string dni = Console.ReadLine();

            if (listaProspectos.Any(p => p.Dni == dni))
            {
                Console.WriteLine("\n[ERROR DE SISTEMA] Este DNI ya se encuentra registrado.");
                Console.WriteLine("Presione ENTER para volver al panel.");
                Console.ReadLine();
                return;
            }

            Console.Write("Ingrese Nombres: ");
            string nombres = Console.ReadLine();
            Console.Write("Ingrese Apellidos: ");
            string apellidos = Console.ReadLine();

            listaProspectos.Add(new Prospecto(dni, nombres, apellidos));
            Console.WriteLine("¡Registrado con éxito! Presione ENTER.");
            Console.ReadLine();
        }

        static void RegistrarLlamada()
        {
            Console.Write("\nIngrese el DNI del postulante a llamar: ");
            string dniBuscado = Console.ReadLine();
            var prospecto = listaProspectos.FirstOrDefault(p => p.Dni == dniBuscado);

            if (prospecto != null)
            {
                Console.WriteLine($"\nLlamando a: {prospecto.Nombres} {prospecto.Apellidos}...");
                Console.WriteLine("¿Cuál fue el resultado de la llamada?");
                Console.WriteLine("1. Está Interesado");
                Console.WriteLine("2. Volver a llamar más tarde");
                Console.WriteLine("3. Ya se Matriculó");
                Console.Write("Opción: ");

                string res = Console.ReadLine();

                if (res == "1") prospecto.ActualizarEstado(Tipificacion.Interesado);
                else if (res == "3") prospecto.ActualizarEstado(Tipificacion.Matriculado);
                else if (res == "2")
                {
                    Console.Write("¿En cuántos MINUTOS desea que el sistema le avise para volver a llamar?: ");
                    if (int.TryParse(Console.ReadLine(), out int minutos))
                    {
                        prospecto.ActualizarEstado(Tipificacion.VolverALlamar, minutos);
                    }
                    else
                    {
                        Console.WriteLine("Error: Ingrese un valor numérico válido. Presione ENTER.");
                        Console.ReadLine();
                    }
                }
            }
            else
            {
                Console.WriteLine("No se encontró ese DNI. Presione ENTER.");
                Console.ReadLine();
            }
        }

        static void EditarProspecto()
        {
            Console.Write("\nIngrese el DNI del postulante a editar: ");
            string dniBuscado = Console.ReadLine();
            var prospecto = listaProspectos.FirstOrDefault(p => p.Dni == dniBuscado);

            if (prospecto != null)
            {
                Console.WriteLine($"\nEditando a: {prospecto.Nombres} {prospecto.Apellidos}");
                Console.Write("Nuevos Nombres (deje en blanco para no cambiar): ");
                string nuevosNombres = Console.ReadLine();

                Console.Write("Nuevos Apellidos (deje en blanco para no cambiar): ");
                string nuevosApellidos = Console.ReadLine();

                prospecto.EditarDatos(nuevosNombres, nuevosApellidos);
                Console.WriteLine("¡Datos actualizados exitosamente! Presione ENTER.");
            }
            else
            {
                Console.WriteLine("DNI no encontrado. Presione ENTER.");
            }
            Console.ReadLine();
        }

        static void EliminarProspecto()
        {
            Console.Write("\nIngrese el DNI del postulante a ELIMINAR: ");
            string dniBuscado = Console.ReadLine();
            var prospecto = listaProspectos.FirstOrDefault(p => p.Dni == dniBuscado);

            if (prospecto != null)
            {
                Console.Write($"¿Está seguro de eliminar a {prospecto.Nombres}? (S/N): ");
                if (Console.ReadLine().ToUpper() == "S")
                {
                    listaProspectos.Remove(prospecto);
                    Console.WriteLine("Postulante eliminado del sistema. Presione ENTER.");
                }
            }
            else
            {
                Console.WriteLine("DNI no encontrado. Presione ENTER.");
            }
            Console.ReadLine();
        }
    }
}