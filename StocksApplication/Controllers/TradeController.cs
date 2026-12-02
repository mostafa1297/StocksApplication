using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Rotativa.AspNetCore;
using ServicesContracts.DTO;
using ServicesContracts.Intrerfaces;
using StocksApplication.Options;
using StocksApplication.ViewModels;
using System.Text.Json;

namespace StocksApplication.Controllers
{
    public class TradeController : Controller
    {
        private readonly IStocksService _stocksService;
        private readonly IFinnhubService _finnhubService;
        private readonly TradingOptions _options;

        public TradeController(IStocksService stocksService, IFinnhubService finnhubService, IOptions<TradingOptions> options)
        {
            _stocksService = stocksService;
            _finnhubService = finnhubService;
            _options = options.Value;
        }

        [HttpGet("/Trade/Index")]
        [HttpGet("/")]
        public async Task<IActionResult> Index(string? stockSymbol, uint? orderQuantity)
        {

            var selectedStockSymbol = string.IsNullOrWhiteSpace(stockSymbol) ? _options.DefaultStockSymbol : stockSymbol;

            if (string.IsNullOrWhiteSpace(selectedStockSymbol))
                return Problem("Default stock symbol is missing.");

            uint selectedOrderQuantity = orderQuantity ?? _options.DefaultOrderQuantity;

            var quote = await _finnhubService.GetStockPriceQuote(selectedStockSymbol);
            var companyProfile = await _finnhubService.GetCompanyProfile(selectedStockSymbol);

            if (companyProfile == null)
                return Problem("Finnhub did not return a Company Profile.");

            string? companyName = companyProfile?["name"].ToString();

            if (quote == null)
                return Problem("Finnhub did not return a Stock Price Quote.");

            double currentPrice = ((JsonElement)quote["c"]).GetDouble();


            StockTrade stockTrade = new StockTrade()
            {
                StockName = companyName,
                StockSymbol = selectedStockSymbol,
                Price = currentPrice,
                Quantity = selectedOrderQuantity
            };

            return View(stockTrade);
        }
        // Buy Order
        [HttpPost("/Trade/BuyOrder")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyOrder(
            string stockSymbol,
            uint orderQuantity)
        {
            if (string.IsNullOrWhiteSpace(stockSymbol))
                return BadRequest("Stock symbol is required.");

            if (orderQuantity == 0)
                return BadRequest("Quantity must be greater than zero.");

            var quote = await _finnhubService
                .GetStockPriceQuote(stockSymbol);

            var companyProfile = await _finnhubService
                .GetCompanyProfile(stockSymbol);

            if (quote == null || companyProfile == null)
                return Problem("Could not retrieve stock information.");

            string stockName = companyProfile["name"].ToString()!;

            double currentPrice =
                ((JsonElement)quote["c"]).GetDouble();

            BuyOrderRequest buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = stockSymbol,
                StockName = stockName,
                Quantity = orderQuantity,
                Price = currentPrice,
                DateAndTimeOfOrder = DateTime.Now
            };

            await _stocksService.CreateBuyOrder(buyOrderRequest);

            return RedirectToAction(nameof(Index), new
            {
                stockSymbol = stockSymbol,
                orderQuantity = orderQuantity
            });
        }

        // Sell Order
        [HttpPost("/Trade/SellOrder")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SellOrder(
            string stockSymbol,
            uint orderQuantity)
        {
            if (string.IsNullOrWhiteSpace(stockSymbol))
                return BadRequest("Stock symbol is required.");

            if (orderQuantity == 0)
                return BadRequest("Quantity must be greater than zero.");

            var quote = await _finnhubService
                .GetStockPriceQuote(stockSymbol);

            var companyProfile = await _finnhubService
                .GetCompanyProfile(stockSymbol);

            if (quote == null || companyProfile == null)
                return Problem("Could not retrieve stock information.");

            string stockName = companyProfile["name"].ToString()!;

            double currentPrice =
                ((JsonElement)quote["c"]).GetDouble();

            SellOrderRequest sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = stockSymbol,
                StockName = stockName,
                Quantity = orderQuantity,
                Price = currentPrice,
                DateAndTimeOfOrder = DateTime.Now
            };

            await _stocksService.CreateSellOrder(sellOrderRequest);

            return RedirectToAction(nameof(Index), new
            {
                stockSymbol = stockSymbol,
                orderQuantity = orderQuantity
            });
        }


        [HttpGet("/Trade/Orders")]
        public async Task<IActionResult> Orders()
        {
            var buyOrderResponses = await _stocksService.GetBuyOrders();
            var sellOrderResponses = await _stocksService.GetSellOrders();

            Orders orders = new Orders()
            {
                BuyOrders = buyOrderResponses,
                SellOrders = sellOrderResponses

            };

            return View(orders);
        }


        [HttpGet("/Trade/OrdersPDF")]
        public async Task<IActionResult> OrdersPDF()
        {
            var buyOrderResponses = await _stocksService.GetBuyOrders();
            var sellOrderResponses = await _stocksService.GetSellOrders();

            OrdersPDFViewModel orders = new OrdersPDFViewModel()
            {
                BuyOrders = buyOrderResponses,
                SellOrders = sellOrderResponses
            };

            return new ViewAsPdf("OrdersPDF", orders)
            {
                FileName = "Orders.pdf"
            };
        }
    }
}