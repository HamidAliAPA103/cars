namespace WebApplication1.Models
{
    public class Fine
    {
        public int Id { get; set; }
        public int carId { get; set; }
        public int Amond { get; set; }
        public int ViolationId { get; set; }
        public DateTime Date { get; set; }
        public bool isPaid { get; set; }

    }
}
