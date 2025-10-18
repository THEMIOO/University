using System.Text;
using University.Common;
using University.Domain;

namespace University.Services
{
    // Este servicio maneja operaciones relacionadas con Materias, grupos y estudiantes.
    public class CourseService : ICourseService
    {
        private readonly Teacher _teacher; // Dependencia inyectada del profesor que administra los Materias.

        // Constructor que recibe un objeto del tipo profesor (Teacher).
        public CourseService(Teacher teacher)
        {
            _teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
        }

        // Método para agregar una nueva materia. 
        public OperationResult AddCourse(string code, string name)
        {
            try
            {
                var c = new Course(code, name);
                _teacher.AddCourse(c);
                return OperationResult.Ok($"Materia {code} - {name} creado.", c);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        // Método para agregar un grupo a una materia existente.
        public OperationResult AddGroupToCourse(string courseCode, string groupCode, string schedule)
        {
            try
            {
                var course = _teacher.GetCourse(courseCode);
                var g = new Group(groupCode, schedule);
                course.AddGroup(g);
                return OperationResult.Ok($"Grupo {groupCode} agregado a {course.Name}.", g);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        // Método para agregar un estudiante a un grupo específico de una materia.
        public OperationResult AddStudent(string courseCode, string groupCode, string matricula, string nombre, string tipo)
        {
            try
            {
                var group = _teacher.GetCourse(courseCode).GetGroup(groupCode);
                Student s = tipo.Trim().ToLower() switch
                {
                    "presencial" => new OnsiteStudent(matricula, nombre),
                    "distancia" or "a distancia" or "remoto" => new RemoteStudent(matricula, nombre),
                    _ => throw new ArgumentException("Tipo de estudiante inválido. Use 'presencial' o 'distancia'.")
                };
                group.AddStudent(s);
                return OperationResult.Ok($"Estudiante {s} agregado al grupo {groupCode}.", s);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        // Método para agregar una calificación a un estudiante en un grupo específico de una materia.
        public OperationResult AddGrade(string courseCode, string groupCode, string matricula, AssessmentType type, decimal score)
        {
            try
            {
                var group = _teacher.GetCourse(courseCode).GetGroup(groupCode);
                var student = group.Students.Single(s => s.Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase));
                student.AddAssessment(Assessment.Create(type, score));
                return OperationResult.Ok($"Calificación registrada para {student.Matricula}.");
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        // Método para listar las calificaciones de todos los estudiantes en un grupo específico de una materia.
        public OperationResult ListGrades(string courseCode, string groupCode)
        {
            try
            {
                var group = _teacher.GetCourse(courseCode).GetGroup(groupCode);
                var sb = new StringBuilder();
                sb.AppendLine($"Reporte de calificaciones - Materia: {courseCode} Grupo: {groupCode}");
                sb.AppendLine("Matrícula | Nombre | Tipo | Prom.Exámenes | Prom.Prácticas | Final | Estado");

                foreach (var s in group.Students.OrderBy(x => x.Matricula))
                {
                    var exams = s.Average(AssessmentType.Exam);
                    var practices = s.Average(AssessmentType.Practice);
                    var final = s.FinalGrade();
                    var estado = s.IsApproved() ? "Aprobado" : "Reprobado";

                    sb.AppendLine($"{s.Matricula} | {s.Nombre} | {s.GetType().Name.Replace("Student", "")} | {exams,6:F2} | {practices,6:F2} | {final,6:F2} | {estado}");
                }

                return OperationResult.Ok(data: sb.ToString());
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }

        // Método para calcular el porcentaje de estudiantes aprobados en un grupo específico de una materia.
        public OperationResult ApprovedPercentage(string courseCode, string groupCode, decimal minGrade = 70m)
        {
            try
            {
                var group = _teacher.GetCourse(courseCode).GetGroup(groupCode);
                if (group.Students.Count == 0) return OperationResult.Ok("No hay estudiantes en el grupo.", 0m);

                var approved = group.Students.Count(s => s.FinalGrade() >= minGrade);
                var pct = Math.Round(approved * 100m / group.Students.Count, 2);
                return OperationResult.Ok($"Aprobados: {approved}/{group.Students.Count} ({pct}%).", pct);
            }
            catch (Exception ex)
            {
                return OperationResult.Fail(ex.Message);
            }
        }
    }
}