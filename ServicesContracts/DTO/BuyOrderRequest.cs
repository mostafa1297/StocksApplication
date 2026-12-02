using Entities;
using ServicesContracts.CustomValidations;
using System.ComponentModel.DataAnnotations;

namespace ServicesContracts.DTO
{
    public class BuyOrderRequest
    {
        [Required]
        [StringLength(40)]
        public string? StockSymbol { get; set; }

        [Required]
        [StringLength(40)]
        public string? StockName { get; set; }

        [MinimumDate("2000/1/1")]
        public DateTime DateAndTimeOfOrder { get; set; }

        [Range(1, 100000)]
        public uint Quantity { get; set; }

        [Range(1, 10000)]
        public double Price { get; set; }


        public BuyOrder ToBuyOrder()
        {
                return new BuyOrder()
                {
                    StockSymbol = StockSymbol,
                    StockName = StockName,
                    DateAndTimeOfOrder = DateAndTimeOfOrder,
                    Quantity = Quantity,
                    Price = Price
                };
        }
    }
}
