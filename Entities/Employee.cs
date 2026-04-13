namespace FreeBilling_PluralSight._10_.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double BillingRate { get; set; }
        public string? ImageUrl { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
