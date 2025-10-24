//Ejercicio caso #2

using System;
using System.Collections.Generic;


namespace Ejercicio
{
    class Program
    {
        static void Main()
        {
            //Crear la cola donde se guardarán las peticiones de los estudiantes
            Queue<string> peticiones = new Queue<string>();

            int opcion = 0; //Manejar el menu de ocpiones

            do
            {
                //MENU DE OPCIONES
                Console.WriteLine("\n🔻BIENVENIDO");
                Console.WriteLine("\nGESTIÓN DE SERVIDOR WEB UNIVERSITARIO DE SEVICIOS EN LÍNEA");
                Console.WriteLine("📋MENÚ:");
                Console.WriteLine("1 - Registrar nueva solicitud");
                Console.WriteLine("2 - Atender solicitud más antigua");
                Console.WriteLine("3 - Mostrar todas las solicitudes pendientes");
                Console.WriteLine("4 - Verificar si hay solicitudes pendientes");
                Console.WriteLine("5 - Salir del programa");
                Console.WriteLine("\nPor favor, inserta una opción:");

                //Validaciones para ingresar la opción correspondiente al menú
                while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < 1 || opcion > 5)
                {
                    Console.WriteLine("La opción ingresada no es válida, por favor inténtalo de nuevo");
                }

                //Bucle para el menú
                switch (opcion)
                {
                    //Encolar o agregar una nueva solicitud en el sistema
                    case 1:
                        Console.WriteLine("\n📌INSERTARÁS UNA NUEVA PETICIÓN AL SISTEMA");
                        Console.WriteLine("Por favor, escribe el número correspondiente a la solicitud a ingresar: \n1. Consulta de notas \n2. Inscripción de materias \n3. Descarga de materiales");

                        //Validación para insertar una petición al sistema
                        int numero_peticion; 
                        while (!int.TryParse(Console.ReadLine(), out numero_peticion) || numero_peticion < 1 || numero_peticion > 3)
                        {
                            Console.WriteLine("Opción inválida. Por favor inserta un número entero dentro del rango establecido.");
                        }

                        //Insertar la petición según el número ingresado
                        if (numero_peticion == 1)
                        {
                            peticiones.Enqueue("Consulta de notas");
                        }
                        else if (numero_peticion == 2)
                        {
                            peticiones.Enqueue("Inscripción de materias");
                        }
                        else
                        {
                            peticiones.Enqueue("Descarga de materiales");
                        }

                        Console.WriteLine("\nPetición agregada correctamente");
                        break;

                    //Desencolar o atender la solicitud correspondiente
                    case 2:
                        Console.WriteLine("\n📌ATENDERÁS LA SOLICITUD CORRESPONDIENTE EN EL SISTEMA");
                        if (peticiones.Count > 0)
                        {
                            Console.WriteLine("Se ha atendido la solicitud ingresada de: " + peticiones.Dequeue());
                        }
                        else
                        {
                            Console.WriteLine("No hay solicitudes pendientes por atender.");
                        }
                        break;

                    //Imprimir o mostrar todas las solicitudes en la cola
                    case 3:
                        Console.WriteLine("\n📌MOSTREMOS EL REGISTRO DE PETICIONES Y SOLICITUDES");
                        if (peticiones.Count > 0)
                        {
                            Console.WriteLine("Las siguientes solicitudes están actualmente en el registro:");
                            foreach (string datos in peticiones)
                            {
                                Console.WriteLine($"- {datos}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No hay solicitudes registradas actualmente.");
                        }
                        break;

                    //Verificar si hay solicitudes pendientes
                    case 4:
                        Console.WriteLine("\n📌VERIFIQUEMOS SI HAY SOLICITUDES POR ATENDER");

                        if (peticiones.Count > 0)
                        {
                            Console.WriteLine("Las siguientes solicitudes aún están pendientes por atender:");
                            foreach (string dato in peticiones)
                            {
                                Console.WriteLine($"- {dato}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Todas las solicitudes han sido aprobadas correctamente. No hay elementos.");
                        }
                        break;
                }

            } while (opcion != 5);

            Console.WriteLine("\nEl programa ha sido finalizado correctamente. Hasta pronto");
        }
    }
}
