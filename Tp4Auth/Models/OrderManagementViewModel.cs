namespace Tp4Auth.Models
{
    public class OrderManagementViewModel
    {
        public string SelectedStatus { get; set; }
        public IEnumerable<Order> Orders { get; set; }
    }
}
