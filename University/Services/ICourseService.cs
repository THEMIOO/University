using University.Common;
using University.Domain;

namespace University.Services
{
    // Esta interfaz define los servicios relacionados con la gestión de Materias, grupos, estudiantes y calificaciones.
    public interface ICourseService
    {
        OperationResult AddCourse(string code, string name); // Agrega un nuevo Materia al sistema.
        OperationResult AddGroupToCourse(string courseCode, string groupCode, string schedule); // Agrega un nuevo grupo a una materia existente.
        OperationResult AddStudent(string courseCode, string groupCode, string matricula, string nombre, string tipo); // Agrega un nuevo estudiante a un grupo específico de una materia.
        OperationResult AddGrade(string courseCode, string groupCode, string matricula, AssessmentType type, decimal score); // Registra una calificación para un estudiante en un grupo específico de una materia.
        OperationResult ListGrades(string courseCode, string groupCode); // Lista todas las calificaciones de los estudiantes en un grupo específico de una materia.
        OperationResult ApprovedPercentage(string courseCode, string groupCode, decimal minGrade = 70m); // Calcula el porcentaje de estudiantes aprobados en un grupo específico de una materia.
    }
}