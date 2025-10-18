using University.Common;
using University.Domain;
using University.Services;

namespace University.UI
{
    public static class ConsoleMenu
    {
        public static void Run(ICourseService service)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("==============================");
                Console.WriteLine(" Gestión de Estudiantes ");
                Console.WriteLine("==============================");
                Console.WriteLine("1) Crear Materia");
                Console.WriteLine("2) Agregar grupo a Materia");
                Console.WriteLine("3) Agregar estudiante a grupo");
                Console.WriteLine("4) Registrar calificación");
                Console.WriteLine("5) Mostrar listado de calificaciones por grupo");
                Console.WriteLine("6) Porcentaje de aprobados por grupo");
                Console.WriteLine("0) Salir");
                Console.Write("Seleccione una opción: ");

                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.Trim() == "0") break;

                try
                {
                    switch (input.Trim())
                    {
                        case "1":
                            CreateCourse(service);
                            break;
                        case "2":
                            AddGroup(service);
                            break;
                        case "3":
                            AddStudent(service);
                            break;
                        case "4":
                            AddGrade(service);
                            break;
                        case "5":
                            ListGrades(service);
                            break;
                        case "6":
                            ApprovedPct(service);
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private static void CreateCourse(ICourseService s)
        {
            Console.Write("Código del Materia: ");
            var code = Console.ReadLine() ?? string.Empty;
            Console.Write("Nombre del Materia: ");
            var name = Console.ReadLine() ?? string.Empty;
            Print(s.AddCourse(code, name));
        }

        private static void AddGroup(ICourseService s)
        {
            Console.Write("Código del Materia: ");
            var course = Console.ReadLine() ?? string.Empty;
            Console.Write("Código del grupo: ");
            var group = Console.ReadLine() ?? string.Empty;
            Console.Write("Horario (ej: Lu/Mi 6-8pm): ");
            var schedule = Console.ReadLine() ?? string.Empty;
            Print(s.AddGroupToCourse(course, group, schedule));
        }

        private static void AddStudent(ICourseService s)
        {
            Console.Write("Código del Materia: ");
            var course = Console.ReadLine() ?? string.Empty;
            Console.Write("Código del grupo: ");
            var group = Console.ReadLine() ?? string.Empty;
            Console.Write("Matrícula: ");
            var mat = Console.ReadLine() ?? string.Empty;
            Console.Write("Nombre: ");
            var name = Console.ReadLine() ?? string.Empty;
            Console.Write("Tipo (presencial/distancia): ");
            var tipo = Console.ReadLine() ?? string.Empty;
            Print(s.AddStudent(course, group, mat, name, tipo));
        }

        private static void AddGrade(ICourseService s)
        {
            Console.Write("Código del Materia: ");
            var course = Console.ReadLine() ?? string.Empty;
            Console.Write("Código del grupo: ");
            var group = Console.ReadLine() ?? string.Empty;
            Console.Write("Matrícula: ");
            var mat = Console.ReadLine() ?? string.Empty;
            Console.Write("Tipo de evaluación (1=Examen, 2=Práctica): ");
            var t = Console.ReadLine();
            Console.Write("Calificación (0-100): ");
            var sc = Console.ReadLine();

            if (!int.TryParse(t, out var typeInt) || (typeInt != 1 && typeInt != 2))
                throw new ArgumentException("Tipo inválido (use 1 o 2)");
            if (!decimal.TryParse(sc, out var score))
                throw new ArgumentException("Calificación inválida");

            var type = (AssessmentType)typeInt;
            Print(s.AddGrade(course, group, mat, type, score));
        }

        private static void ListGrades(ICourseService s)
        {
            Console.Write("Código del Materia: ");
            var course = Console.ReadLine() ?? string.Empty;
            Console.Write("Código del grupo: ");
            var group = Console.ReadLine() ?? string.Empty;

            var result = s.ListGrades(course, group);
            if (result.Success && result.Data is string text)
            {
                Console.WriteLine();
                Console.WriteLine(text);
            }
            else
            {
                Print(result);
            }
        }

        private static void ApprovedPct(ICourseService s)
        {
            Console.Write("Código del Materia: ");
            var course = Console.ReadLine() ?? string.Empty;
            Console.Write("Código del grupo: ");
            var group = Console.ReadLine() ?? string.Empty;
            Print(s.ApprovedPercentage(course, group));
        }

        private static void Print(OperationResult r)
        {
            Console.WriteLine(r.Success ? $"✔ {r.Message}" : $"✖ {r.Message}");
        }
    }
}
