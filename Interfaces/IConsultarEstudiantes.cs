using EstudiantesProject.Entities;
using System.Collections.Generic;

namespace EstudiantesProject.Interfaces
{
    public interface IConsultarEstudiantes
    {
        List<Estudiante> ObtenerTodos();
        void AgregarEstudiante(string nombre, int edad, string carrera, string cuatrimestre, string matricula);
    }
}
