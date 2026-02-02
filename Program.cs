using EstudiantesProject.Services;
using System;
using EstudiantesProject.Entities;

namespace EstudiantesProject
{
    class Program
    {
        static void Main(string[] args)
        {
            var servicio = new ConsultarEstudiantesService();
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n--- Gestión de Estudiantes ---");
                Console.WriteLine("1. Añadir nuevo estudiante");
                Console.WriteLine("2. Mostrar todos los estudiantes");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("\n--- Añadir Nuevo Estudiante ---");
                        Console.Write("Nombre: ");
                        string nombre = Console.ReadLine();

                        Console.Write("Edad: ");
                        int edad;
                        while (!int.TryParse(Console.ReadLine(), out edad))
                        {
                            Console.WriteLine("Entrada inválida. Por favor, ingrese un número para la edad: ");
                        }

                        Console.Write("Carrera: ");
                        string carrera = Console.ReadLine();

                        Console.Write("Cuatrimestre: ");
                        string cuatrimestre = Console.ReadLine();

                        Console.Write("Matrícula: ");
                        string matricula = Console.ReadLine();

                        servicio.AgregarEstudiante(nombre, edad, carrera, cuatrimestre, matricula);
                        Console.WriteLine("Estudiante añadido con éxito.");
                        break;
                    case "2":
                        Console.WriteLine("\n--- Lista de Estudiantes ---");
                        List<Estudiante> estudiantes = servicio.ObtenerTodos();
                        if (estudiantes.Count == 0)
                        {
                            Console.WriteLine("No hay estudiantes registrados.");
                        }
                        else
                        {
                            foreach (var estudiante in estudiantes)
                            {
                                Console.WriteLine($"- Nombre: {estudiante.Nombre}, Edad: {estudiante.Edad}, Carrera: {estudiante.Carrera}, Cuatrimestre: {estudiante.Cuatrimestre}, Matrícula: {estudiante.Matricula}");
                            }
                        }
                        break;
                    case "3":
                        continuar = false;
                        Console.WriteLine("Saliendo del programa. ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }
            }
        }
    }
}