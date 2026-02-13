namespace WepApiFirstProject.DTOs
{
    public class UpdateProduct
    {
        public int OldId { get; set; }
        public string Product { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
    }
}