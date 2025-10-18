namespace University.Domain
{
    // Estudiante Remoto
    public sealed class RemoteStudent : Student
    {
        public RemoteStudent(string matricula, string nombre) : base(matricula, nombre) { }

        // En Remoto: 60% exámenes, 40% prácticas
        protected override decimal CalculateFinalGrade(decimal examsAvg, decimal practicesAvg)
            => examsAvg * 0.60m + practicesAvg * 0.40m;
    }
}
