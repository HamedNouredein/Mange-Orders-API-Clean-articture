using System.ComponentModel.DataAnnotations;

namespace Order.Application.DTOs.OrderDTO
{
    public class CreateOrderDTO
    {
        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337")]
        public decimal TotalAmount { get; set; }
    }
}
