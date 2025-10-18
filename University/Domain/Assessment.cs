namespace University.Domain
{
    // Este registro representa una asignacion con un tipo y una calificación.
    public record Assessment(AssessmentType Type, decimal Score)
    {
        public static Assessment Create(AssessmentType type, decimal score)
        {
            if (score < 0 || score > 100)
                throw new ArgumentOutOfRangeException(nameof(score), "La calificación debe estar entre 0 y 100.");
            return new Assessment(type, Math.Round(score, 2));
        }
    }
}