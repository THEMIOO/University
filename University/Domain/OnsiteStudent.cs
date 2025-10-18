namespace University.Domain
{
    // Estudiante presencial
    public sealed class OnsiteStudent : Student
    {
        public OnsiteStudent(string matricula, string nombre) : base(matricula, nombre) { }

        // Presencial: 70% exámenes, 30% prácticas
        protected override decimal CalculateFinalGrade(decimal examsAvg, decimal practicesAvg)
            => examsAvg * 0.70m + practicesAvg * 0.30m;
    }
}
