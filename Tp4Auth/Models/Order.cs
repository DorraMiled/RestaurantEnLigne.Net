namespace Tp4Auth.Models
{
    public enum OrderStatus
    {
        EnAttente,
        EnCours,
        Livree,
        Annulee
    }
    public class Order
    {
        public Order()
        {
            OrderItems = new List<OrderItem>();
        }
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser User { get; set; }
        public decimal TotalAmout { get; set; }
        public OrderStatus Status { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
        public int? Avis { get; set; }
        public string? Commentaire { get; set; }  

    }
}
