namespace FreeBilling_PluralSight._10_.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int AdressId { get; set; }
        public Adress Adress { get; set; }
        public string? Contact { get; set; }
        public string? Phone { get; set; }
    }
}
