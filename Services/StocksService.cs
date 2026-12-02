using ServicesContracts.DTO;
using ServicesContracts.Helpers;
using ServicesContracts.Intrerfaces;

namespace Services
{
    public class StocksService : IStocksService
    {
        private StockMarketDbContext _db;

        public StocksService(StockMarketDbContext stockMarketDbContext)
        {
            _db = stockMarketDbContext;
        }

        public async Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest? buyOrderRequest)
        {
            if (buyOrderRequest is null)
                throw new ArgumentNullException();

            if (buyOrderRequest.StockSymbol is null)
                throw new ArgumentException();

            ValidationsHelper.CheckValidations(buyOrderRequest);

            var buyOrder = buyOrderRequest.ToBuyOrder();
            buyOrder.BuyOrderID = Guid.NewGuid();

            await _db.BuyOrders.AddAsync(buyOrder);
            await _db.SaveChangesAsync();

            return buyOrder.ToBuyOrderResponse();
        }

        public async Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest)
        {
            if (sellOrderRequest is null)
                throw new ArgumentNullException();

            if (sellOrderRequest.StockSymbol is null)
                throw new ArgumentException();

            ValidationsHelper.CheckValidations(sellOrderRequest);

            var sellOrder = sellOrderRequest.ToSellOrder();
            sellOrder.SellOrderID = Guid.NewGuid();

            await _db.SellOrders.AddAsync(sellOrder);
            await _db.SaveChangesAsync();

            return sellOrder.ToSellOrderResponse();
        }

        public Task<List<BuyOrderResponse>> GetBuyOrders()
        {
            return Task.FromResult(_db.BuyOrders.Select(order => order.ToBuyOrderResponse()).ToList());
        }

        public Task<List<SellOrderResponse>> GetSellOrders()
        {
            return Task.FromResult(_db.SellOrders.Select(order => order.ToSellOrderResponse()).ToList());
        }


    }
}
