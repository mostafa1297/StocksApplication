using ServicesContracts.DTO;

namespace StocksApplication.ViewModels
{
    public class Orders
    {
        public List<BuyOrderResponse>? BuyOrders { get; set; } = new();
        public List<SellOrderResponse>? SellOrders { get; set; } = new();
    }
}

