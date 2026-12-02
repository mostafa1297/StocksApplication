using Entities;

namespace ServicesContracts.DTO
{
    public class SellOrderResponse
    {
        public Guid SellOrderID { get; set; }
        public string? StockSymbol { get; set; }
        public string? StockName { get; set; }
        public DateTime DateAndTimeOfOrder { get; set; }
        public uint Quantity { get; set; }
        public double Price { get; set; }
        public double TradeAmount { get; set; }

        public override bool Equals(object? obj)
        {
            if (obj is null)
                return false;

            if (typeof(SellOrderResponse) != obj.GetType())
                return false;

            var sellOrderResponse = (SellOrderResponse)obj;

            if (sellOrderResponse.SellOrderID == SellOrderID && sellOrderResponse.DateAndTimeOfOrder == DateAndTimeOfOrder)
                return true;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(SellOrderID, DateAndTimeOfOrder);
        }
    }

    public static class SellOrderExtentions
    {
        public static SellOrderResponse ToSellOrderResponse(this SellOrder sellOrder)
        {
             return new SellOrderResponse()
            {
                SellOrderID = sellOrder.SellOrderID,
                StockSymbol = sellOrder.StockSymbol,
                StockName = sellOrder.StockName,
                DateAndTimeOfOrder = sellOrder.DateAndTimeOfOrder,
                Quantity = sellOrder.Quantity,
                Price = sellOrder.Price,
                TradeAmount = sellOrder.Price * sellOrder.Quantity
            };
        }
    }
}
