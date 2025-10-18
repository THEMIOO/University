namespace University.Domain
{
    // Representa a un estudiante en la universidad
    public abstract class Student
    {
        public Guid Id { get; } = Guid.NewGuid(); // Identificador único del estudiante
        public string Matricula { get; init; } // Matrícula del estudiante
        public string Nombre { get; init; } // Nombre del estudiante

        private readonly List<Assessment> _assessments = new(); // Lista de asignaciones del estudiante
        public IReadOnlyList<Assessment> Assessments => _assessments;

        protected Student(string matricula, string nombre)
        {
            Matricula = string.IsNullOrWhiteSpace(matricula)
                ? throw new ArgumentException("Matrícula requerida", nameof(matricula))
                : matricula.Trim();
            Nombre = string.IsNullOrWhiteSpace(nombre)
                ? throw new ArgumentException("Nombre requerido", nameof(nombre))
                : nombre.Trim();
        }

        public void AddAssessment(Assessment a) => _assessments.Add(a);

        public decimal Average(AssessmentType type)
        {
            var items = _assessments.Where(x => x.Type == type).ToList();
            if (items.Count == 0) return 0m;
            return Math.Round(items.Average(x => x.Score), 2);
        }

        public decimal FinalGrade()
        {
            var exams = Average(AssessmentType.Exam);
            var practices = Average(AssessmentType.Practice);
            var result = CalculateFinalGrade(exams, practices);
            return Math.Clamp(Math.Round(result, 2), 0m, 100m);
        }

        protected abstract decimal CalculateFinalGrade(decimal examsAvg, decimal practicesAvg);

        public bool IsApproved(decimal min = 70m) => FinalGrade() >= min;

        public override string ToString() => $"{Matricula} - {Nombre} ({GetType().Name})";
    }
}
