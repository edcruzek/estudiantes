using EstudiantesProject.Entities;
using EstudiantesProject.Interfaces;
using System.Collections.Generic;

namespace EstudiantesProject.Services
{
    public class ConsultarEstudiantesService : IConsultarEstudiantes
    {
        private readonly List<Estudiante> _estudiantes;

        public ConsultarEstudiantesService()
        {
            _estudiantes = new List<Estudiante>
            {
                new Estudiante { Nombre = "Juan Perez", Edad = 20, Carrera = "Ingeniería de Software", Cuatrimestre = "7mo", Matricula = "S001" },
                new Estudiante { Nombre = "Maria Lopez", Edad = 22, Carrera = "Derecho", Cuatrimestre = "8vo", Matricula = "S002" },
                new Estudiante { Nombre = "Carlos Gomez", Edad = 19, Carrera = "Medicina", Cuatrimestre = "4to", Matricula = "S003" },
                new Estudiante { Nombre = "Ana Martinez", Edad = 21, Carrera = "Arquitectura", Cuatrimestre = "9no", Matricula = "S004" },
                new Estudiante { Nombre = "Pedro Rodriguez", Edad = 23, Carrera = "Contabilidad", Cuatrimestre = "10mo", Matricula = "S005" }
            };
        }

        public void AgregarEstudiante(string nombre, int edad, string carrera, string cuatrimestre, string matricula)
        {
            var nuevoEstudiante = new Estudiante
            {
                Nombre = nombre,
                Edad = edad,
                Carrera = carrera,
                Cuatrimestre = cuatrimestre,
                Matricula = matricula
            };
            _estudiantes.Add(nuevoEstudiante);
        }

        public List<Estudiante> ObtenerTodos()
        {
            return _estudiantes;
        }
    }
}
