//using log4net.Repository.Hierarchy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Options;
using TMD.PricePrediction;
using TMD.PricePrediction.Classes;
using TMDInvestments.Context;
using TMDInvestments.Models;

namespace TMD.EquitiesPrediction.StockService
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        Helper? helper = null;
        private readonly ETradeSettings? _eTradeSettings;
        private readonly SchwabSettings? _schwabSettings;
        private readonly yfapiSettings? _yfapiSettings;
        private readonly IHttpClientFactory? _httpClientFactory;
        private IDbContextFactory<TmdContext>? _contextFactory;
        ExecStockPricePredictionSchwab? exec1 = null;
        ExecStockPricePredictionETrade? exec3 = null;


        public Worker(ILogger<Worker> logger, IOptions<ETradeSettings> eTradeSettings, IOptions<SchwabSettings> schwabSettings, IOptions<yfapiSettings> yfapiSettings, IHttpClientFactory httpClientFactory, IDbContextFactory<TmdContext> contextFactory)
        {
            _logger = logger;
            _eTradeSettings = eTradeSettings.Value;
            _schwabSettings = schwabSettings.Value;
            _yfapiSettings = yfapiSettings.Value;
            _httpClientFactory = httpClientFactory;
            _contextFactory = contextFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            ///Test
            bool isMarketOpen = false;
            ///Test
            Helper.Log(_logger, LogLevel.Information, "Technical Analysis! Version " + GetAssemblyVersion());
            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    decimal totalAvailiableforLongTradeSchwab = 00m;
                    decimal totalAvailiableforLongTradeETrade = 00m;
                    List<BuySellCommodity>? BuySellStockList = new List<BuySellCommodity>();
                    helper = new Helper(_logger, _schwabSettings, _eTradeSettings, _yfapiSettings, _contextFactory, _httpClientFactory);
                    exec1 = new ExecStockPricePredictionSchwab(_logger, _eTradeSettings, _schwabSettings, _httpClientFactory, _contextFactory);
                    exec3 = new ExecStockPricePredictionETrade(_logger, _eTradeSettings, _schwabSettings, _httpClientFactory, _contextFactory);
                    if (_logger.IsEnabled(LogLevel.Information))
                    {
                        _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                    }
                    ///Test
                    //helper.CheckETradeOrderStatus(ref totalAvailiableforLongTradeETrade);
                    //helper.CheckSchwabOrderStatus(ref totalAvailiableforLongTradeSchwab);
                    //totalAvailiableforLongTradeSchwab = 50m;
                    //if (totalAvailiableforLongTradeSchwab > 5 || totalAvailiableforLongTradeETrade > 5)
                    //BuySellStockList = helper.GetQuoteList2();
                    //exec3.Exec(totalAvailiableforLongTradeETrade, stoppingToken, ref BuySellStockList);
                    //exec1.Exec(totalAvailiableforLongTradeSchwab, stoppingToken, ref BuySellStockList);
                    //helper.UnloadAgingStocks();                
                    ///Test
                    //if (helper.IsMarketOpenAndPeakForTrading())
                    //{
                    //    Helper.Log(_logger, LogLevel.Information, "Market Open And Peak For Trading.");                    
                    //    //helper.CheckSchwabOrderStatus(ref totalAvailiableforLongTradeSchwab);
                    //    helper.CheckETradeOrderStatus(ref totalAvailiableforLongTradeETrade);
                    //    helper.UnloadAgingStocks();
                    //    //totalAvailiableforLongTradeSchwab = 100;
                    //    //totalAvailiableforLongTradeETrade = 100;
                    //    //if (totalAvailiableforLongTradeSchwab > 5 || totalAvailiableforLongTradeETrade > 5)
                    //    //    BuySellStockList = helper.GetQuoteList2();
                    //    //exec1.Exec(totalAvailiableforLongTradeSchwab, stoppingToken, ref BuySellStockList);
                    //    //exec3.Exec(totalAvailiableforLongTradeETrade, stoppingToken, ref BuySellStockList);
                    //}
                    //else if(helper.IsMarketNearClosing())
                    //{
                    //    exec3.Exec(totalAvailiableforLongTradeETrade, stoppingToken, ref BuySellStockList);
                    //    helper.CheckETradeOrderStatus(ref totalAvailiableforLongTradeETrade);
                    //    Helper.Log(_logger, LogLevel.Information, "Market is near closing time.");
                    //    if (totalAvailiableforLongTradeSchwab > 5 || totalAvailiableforLongTradeETrade > 5)
                    //        BuySellStockList = helper.GetQuoteList2();
                    //    //exec1.Exec(totalAvailiableforLongTradeSchwab, stoppingToken, ref BuySellStockList);                    
                    //}
                    if (helper.IsNotHolidayorWeekend() || isMarketOpen)
                    {
                        helper.CheckETradeOrderStatus(ref totalAvailiableforLongTradeETrade);
                        helper.CheckSchwabOrderStatus(ref totalAvailiableforLongTradeSchwab);
                        if (totalAvailiableforLongTradeSchwab > 5 || totalAvailiableforLongTradeETrade > 5)
                            BuySellStockList = helper.GetQuoteList2();
                        exec3.Exec(totalAvailiableforLongTradeETrade, stoppingToken, ref BuySellStockList);
                        exec1.Exec(totalAvailiableforLongTradeSchwab, stoppingToken, ref BuySellStockList);
                    }
                    /*else*/ if (helper.IsMarketNearClosing())
                    {
                        helper.UnloadAgingStocks();
                    }
                    else
                    {
                        Helper.Log(_logger, LogLevel.Error, "Time is outside of trading window.");
                        //goto ExecCrypto;
                    }
                    exec1 = null;
                    exec3 = null;
                    helper = null;
                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Error.WriteLine($"\n[ERROR] {ex.GetType().Name}: {ex.StackTrace}: {ex.Message}");
                Console.Error.WriteLine(ex.StackTrace);
                Console.ResetColor();

                Environment.ExitCode = 1;
            }
            finally
            {
                //Console.WriteLine("\nPress any key to exit...");
                //if (!Console.IsInputRedirected)
                //{
                //    Console.ReadKey(intercept: true);
                //}
            }
        }
        private string GetAssemblyVersion()
        {
            return GetType().Assembly.GetName().Version.ToString();
        }
        ~Worker()
        {
            exec1 = null;
            exec3 = null;
            helper = null;
            //task1 = null;
        }
    }
}
