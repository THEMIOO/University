namespace University.Domain
{
    // Esta clase representa a un docente con su información básica y los Materias que imparte.
    public class Teacher
    {
        public string Id { get; init; }
        public string FullName { get; init; }

        private readonly List<Course> _courses = new();
        public IReadOnlyList<Course> Courses => _courses;

        public Teacher(string id, string fullName)
        {
            Id = string.IsNullOrWhiteSpace(id) ? throw new ArgumentException("Id requerido") : id.Trim();
            FullName = string.IsNullOrWhiteSpace(fullName) ? throw new ArgumentException("Nombre requerido") : fullName.Trim();
        }

        public bool HasCourse(string code) => _courses.Any(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
        public Course GetCourse(string code) => _courses.Single(c => c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

        public void AddCourse(Course c)
        {
            if (HasCourse(c.Code))
                throw new InvalidOperationException($"El Materia {c.Code} ya está asignado al docente.");
            _courses.Add(c);
        }
    }
}