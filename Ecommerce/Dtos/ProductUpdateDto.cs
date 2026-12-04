namespace Ecommerce.Dtos
{
    public class ProductUpdateDto
    {
        public int Id { get; set; }
        public string ? Name { get; set; }

        public string ? Description { get; set; }

        public Decimal Price { get; set; } 

        public int AvailableQuantity { get; set; }

    }
}
