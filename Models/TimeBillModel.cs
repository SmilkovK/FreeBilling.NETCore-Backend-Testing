namespace FreeBilling_PluralSight._10_.Models
{
    public class TimeBillModel
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int CustomerId { get; set; }
        public double Hours { get; set; }
        public double BillingRate { get; set; }
        public string? WorkPerformed { get; set; }
        public DateTime Date { get; set; }
    }
}
