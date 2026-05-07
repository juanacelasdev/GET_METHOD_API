namespace API_Training.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public decimal Precio { get; set; }
    }
}
