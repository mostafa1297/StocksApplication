using ServicesContracts.DTO;

namespace StocksApplication.ViewModels
{
    public class OrdersPDFViewModel
    {
        public List<BuyOrderResponse> BuyOrders { get; set; }
        public List<SellOrderResponse> SellOrders { get; set; }
    }
}
