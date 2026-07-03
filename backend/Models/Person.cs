namespace GastosBackend.Models
{
    /// <summary>
    /// Representa uma pessoa que participa do controle de gastos.
    /// O identificador é gerado automaticamente pelo backend.
    /// </summary>
    public class Person
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
    }
}
