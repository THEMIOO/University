namespace University.Domain
{
    // Esta clase representa un grupo de estudiantes en una universidad
    public class Group
    {
        public string Code { get; init; } // Código único del grupo
        public string Schedule { get; init; } // Horario del grupo

        private readonly List<Student> _students = new(); // Lista de estudiantes
        public IReadOnlyList<Student> Students => _students;

        public Group(string code, string schedule)
        {
            Code = string.IsNullOrWhiteSpace(code) ? throw new ArgumentException("Código requerido") : code.Trim();
            Schedule = string.IsNullOrWhiteSpace(schedule) ? "N/D" : schedule.Trim();
        }

        public bool ExistsStudent(string matricula) => _students.Any(s => s.Matricula.Equals(matricula, StringComparison.OrdinalIgnoreCase));

        public void AddStudent(Student s)
        {
            if (ExistsStudent(s.Matricula))
                throw new InvalidOperationException($"Ya existe un estudiante con matrícula {s.Matricula} en el grupo {Code}.");
            _students.Add(s);
        }
    }
}