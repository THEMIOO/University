namespace University.Domain
{
    // Esta clase representa una materia con un código, nombre y grupos asociados.
    public class Course
    {
        public string Code { get; init; } // Ejemplo: "TDS-010"
        public string Name { get; init; } // Ejemplo: "Estructura de Datos"

        private readonly List<Group> _groups = new();
        public IReadOnlyList<Group> Groups => _groups;

        public Course(string code, string name)
        {
            Code = string.IsNullOrWhiteSpace(code) ? throw new ArgumentException("Código requerido") : code.Trim();
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Nombre requerido") : name.Trim();
        }

        public bool HasGroup(string code) => _groups.Any(g => g.Code.Equals(code, StringComparison.OrdinalIgnoreCase)); // Esto lo que hace es buscar en la lista de grupos si existe un grupo con el código proporcionado.
        public Group GetGroup(string code) => _groups.Single(g => g.Code.Equals(code, StringComparison.OrdinalIgnoreCase)); // Esto obtiene un grupo específico por su código.

        public void AddGroup(Group g)
        {
            if (HasGroup(g.Code))
                throw new InvalidOperationException($"El grupo {g.Code} ya existe en {Name}.");
            _groups.Add(g);
        }
    }
}
