namespace WepApiFirstProject.DTOs
{
    public class CreateProduct
    {
        public string Product { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
    }
}