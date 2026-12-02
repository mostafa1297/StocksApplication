using Microsoft.EntityFrameworkCore;
using Services;
using ServicesContracts.DTO;
using ServicesContracts.Intrerfaces;

namespace Tests
{
    public class StocksServiceTest
    {
        private readonly IStocksService _stocksService;

        public StocksServiceTest()
        {
            //_stocksService = new StocksService(new StockMarketDbContext(new DbContextOptionsBuilder<StockMarketDbContext>().Options));
            var options = new DbContextOptionsBuilder<StockMarketDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

            _stocksService = new StocksService(new StockMarketDbContext(options));
        }

        #region CreateBuyOrder

        [Fact]
        public async Task CreateBuyOrder_NullBuyOrder()
        {
            BuyOrderRequest? buyOrderRequest = null;

            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                await _stocksService.CreateBuyOrder(buyOrderRequest);
            });
        }

        [Fact]
        public async Task CreateBuyOrder_MinBuyOrderQuantity()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 1000,
                Quantity = 0
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateBuyOrder(buyOrderRequest);
            });
        }

        [Fact]
        public async Task CreateBuyOrder_MaxBuyOrderQuantity()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 1000,
                Quantity = 100001
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateBuyOrder(buyOrderRequest);
            });
        }

        [Fact]
        public async Task CreateBuyOrder_MinPriceOrderQuantity()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 0,
                Quantity = 20000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateBuyOrder(buyOrderRequest);
            });
        }

        [Fact]
        public async Task CreateBuyOrder_MaxPriceOrderQuantity()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 10001,
                Quantity = 10000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateBuyOrder(buyOrderRequest);
            });
        }

        [Fact]
        public async Task CreateBuyOrder_NullStockSymbol()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = null,
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 5000,
                Quantity = 10000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateBuyOrder(buyOrderRequest);
            });
        }

        [Fact]
        public async Task CreateBuyOrder_OldDate()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(1999, 12, 31),
                Price = 5000,
                Quantity = 10000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateBuyOrder(buyOrderRequest);
            });
        }

        [Fact]
        public async Task CreateBuyOrder_ValidBuyOrderRequest()
        {
            BuyOrderRequest? buyOrderRequest = new BuyOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2012, 12, 31),
                Price = 5000,
                Quantity = 10000
            };

            BuyOrderResponse buyOrderResponse = await _stocksService.CreateBuyOrder(buyOrderRequest);

            Assert.True(buyOrderResponse.BuyOrderID != Guid.Empty);

        }

        #endregion

        #region CreateSellOrder

        [Fact]
        public async Task CreateSellOrder_NullSellOrder()
        {
            SellOrderRequest? sellOrderRequest = null;

            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            {
                await _stocksService.CreateSellOrder(sellOrderRequest);
            });
        }

        [Fact]
        public async Task CreateSellOrder_MinSellOrderQuantity()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 1000,
                Quantity = 0
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateSellOrder(sellOrderRequest);
            });
        }

        [Fact]
        public async Task CreateSellOrder_MaxSellOrderQuantity()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 1000,
                Quantity = 100001
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateSellOrder(sellOrderRequest);
            });
        }

        [Fact]
        public async Task CreateSellOrder_MinPriceSellOrderQuantity()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 0,
                Quantity = 20000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateSellOrder(sellOrderRequest);
            });
        }

        [Fact]
        public async Task CreateSellOrder_MaxPriceSellOrderQuantity()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 10001,
                Quantity = 10000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateSellOrder(sellOrderRequest);
            });
        }

        [Fact]
        public async Task CreateSellOrder_NullStockSymbol()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = null,
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2015, 5, 5),
                Price = 5000,
                Quantity = 10000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateSellOrder(sellOrderRequest);
            });
        }

        [Fact]
        public async Task CreateSellOrder_OldDate()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(1999, 12, 31),
                Price = 5000,
                Quantity = 10000
            };

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await _stocksService.CreateSellOrder(sellOrderRequest);
            });
        }

        [Fact]
        public async Task CreateSellOrder_ValidSellOrderRequest()
        {
            SellOrderRequest? sellOrderRequest = new SellOrderRequest()
            {
                StockSymbol = "StockSymbol",
                StockName = "StockName",
                DateAndTimeOfOrder = new DateTime(2012, 12, 31),
                Price = 5000,
                Quantity = 10000
            };

            SellOrderResponse sellOrderResponse = await _stocksService.CreateSellOrder(sellOrderRequest);

            Assert.True(sellOrderResponse.SellOrderID != Guid.Empty);
        }

        #endregion#region GetBuyOrders

        #region GetBuyOrders

        [Fact]
        public async Task GetBuyOrders_EmptyOfData()
        {
            Assert.Empty(await _stocksService.GetBuyOrders());
        }

        [Fact]
        public async Task GetBuyOrders_CheckingData()
        {
            List<BuyOrderRequest> buyOrderRequests = new List<BuyOrderRequest>()
            {
                new BuyOrderRequest()
                {
                    StockSymbol = "StockSymbol1",
                    StockName = "StockName1",
                    DateAndTimeOfOrder = new DateTime(2012, 12, 31),
                    Price = 5000,
                    Quantity = 10000
                },

                new BuyOrderRequest()
                {
                    StockSymbol = "StockSymbol2",
                    StockName = "StockName2",
                    DateAndTimeOfOrder = new DateTime(2015, 1, 2),
                    Price = 3000,
                    Quantity = 12000
                },

                new BuyOrderRequest()
                {
                    StockSymbol = "StockSymbol3",
                    StockName = "StockName3",
                    DateAndTimeOfOrder = new DateTime(2018, 3, 15),
                    Price = 8500,
                    Quantity = 3000
                }
            };

            List<BuyOrderResponse> expectedBuyOrderResponses = new List<BuyOrderResponse>();

            foreach (var order in buyOrderRequests)
            {
                var response = await _stocksService.CreateBuyOrder(order);
                expectedBuyOrderResponses.Add(response);
            }

            var actualBuyOrderResponses = await _stocksService.GetBuyOrders();

            foreach (var expectedBuyOrderResponse in expectedBuyOrderResponses)
            {
                Assert.Contains(expectedBuyOrderResponse, actualBuyOrderResponses);
            }
        }

        #endregion

        #region GetSellOrders

        [Fact]
        public async Task GetSellOrders_EmptyOfData()
        {
            Assert.Empty(await _stocksService.GetSellOrders());
        }

        [Fact]
        public async Task GetSellOrders_CheckingData()
        {
            List<SellOrderRequest> sellOrderRequests = new List<SellOrderRequest>()
            {
                new SellOrderRequest()
                {
                    StockSymbol = "StockSymbol1",
                    StockName = "StockName1",
                    DateAndTimeOfOrder = new DateTime(2012, 12, 31),
                    Price = 5000,
                    Quantity = 10000
                },

                new SellOrderRequest()
                {
                    StockSymbol = "StockSymbol2",
                    StockName = "StockName2",
                    DateAndTimeOfOrder = new DateTime(2015, 1, 2),
                    Price = 3000,
                    Quantity = 12000
                },

                new SellOrderRequest()
                {
                    StockSymbol = "StockSymbol3",
                    StockName = "StockName3",
                    DateAndTimeOfOrder = new DateTime(2018, 3, 15),
                    Price = 8500,
                    Quantity = 3000
                }
            };

            List<SellOrderResponse> expectedSellOrderResponses = new List<SellOrderResponse>();

            foreach (var order in sellOrderRequests)
            {
                var response = await _stocksService.CreateSellOrder(order);
                expectedSellOrderResponses.Add(response);
            }

            var actualSellOrderResponses = await _stocksService.GetSellOrders();

            foreach (var expectedSellOrderResponse in expectedSellOrderResponses)
            {
                Assert.Contains(expectedSellOrderResponse, actualSellOrderResponses);
            }
        }

        #endregion


    }
}
