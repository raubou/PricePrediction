using Coinbase.AdvancedTrade.Enums;
using Coinbase.AdvancedTrade.Models.Public;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;
using TMD.Database.Connect.Managers;
using TMD.PricePrediction;
using TMDInvestment.Models;
using TMDInvestments.Context;
using TMDInvestments.Models;
using TMDInvestments.Services;

namespace TMD.Services.Service
{
    public sealed class IndicesCalculatorV2//<, J, C, T> where S : class/*, new() where J : class*/, new() where C : class, new() where T : class, new()
    {
        ILogger? _log = null;
        SchwabSettings? _settings = null;
        CoinBaseSettings? _coinbaseSettings = null;
        ETradeSettings? _etradeSettings = null;
        IHttpClientFactory? _factory = null;
        SchwabServices? _services;
        CoinBaseService? coinbaseService;
        ETradeService? etradeService;
        MLPricePredict? mlPricePredict;
        TmdContext? _ctx;
        IDbContextFactory<TmdContext> _contextFactory;
        //Manager? manager = null;

        public IndicesCalculatorV2(ILogger log, SchwabSettings settings, IHttpClientFactory factory, IDbContextFactory<TmdContext> contextFactory)
        {
            _log = log;
            _settings = settings;
            _factory = factory;
            _contextFactory = contextFactory;
            _ctx = contextFactory.CreateDbContext();
            //this._helper = helper;
            //this._services = services;
            //if (use31016)
            //{
            //    fastPeriod = 3; slowPeriod = 10; signalPeriod = 16;
            //}
            //else if (use5138)
            //{
            //    fastPeriod = 5; slowPeriod = 13; signalPeriod = 8;
            //}
        }
        public IndicesCalculatorV2(ILogger log, ETradeSettings etradeSettings, IHttpClientFactory factory/*, Helper? helper*/)
        {
            _log = log;
            _etradeSettings = etradeSettings;
            _factory = factory;
            //this._helper = helper;
            //if (use31016)
            //{
            //    fastPeriod = 3; slowPeriod = 10; signalPeriod = 16;
            //}
            //else if (use5138)
            //{
            //    fastPeriod = 5; slowPeriod = 13; signalPeriod = 8;
            //}
        }
        public IndicesCalculatorV2(ILogger log, CoinBaseSettings coinbaseSettings, IHttpClientFactory factory/*, Helper? helper*/)
        {
            _log = log;
            _coinbaseSettings = coinbaseSettings;
            _factory = factory;
            //this._helper = helper;
            //if (use31016)
            //{
            //    fastPeriod = 3; slowPeriod = 10; signalPeriod = 16;
            //}
            //else if (use5138)
            //{
            //    fastPeriod = 5; slowPeriod = 13; signalPeriod = 8;
            //}
        }
        public JsonObject CalculateV2(string symbol, JsonElement quote)
        {
            _services = new SchwabServices(_log, _settings, _factory, _contextFactory);
            //manager = new Manager("", _finnHub, _polygon, _factory, _log);
            mlPricePredict = new MLPricePredict();
            decimal currentPrice = 0m;
            decimal totalVolume = 0m;
            string exchange = string.Empty;
            dynamic? results = null;
            dynamic? ser = null;
            DateTime previewDate = DateTime.Now;
            double days = -7;
            JsonObject output = new JsonObject();
            List<TMDInvestment.Models.CandleItems> candle90 = new List<TMDInvestment.Models.CandleItems>();
            try
            {
                currentPrice = Convert.ToDecimal(quote.GetProperty(symbol.ToUpper()).GetProperty("quote").GetProperty("lastPrice").ToString());
                totalVolume = Convert.ToDecimal(quote.GetProperty(symbol.ToUpper()).GetProperty("quote").GetProperty("totalVolume").ToString());
                exchange = quote.GetProperty(symbol.ToUpper()).GetProperty("reference").GetProperty("exchangeName").ToString();

            }
            catch (Exception ex)
            {
                try
                {
                    currentPrice = Convert.ToDecimal(quote.GetProperty("quote").GetProperty("lastPrice").ToString());
                    totalVolume = Convert.ToDecimal(quote.GetProperty("quote").GetProperty("totalVolume").ToString());
                    exchange = quote.GetProperty("reference").GetProperty("exchangeName").ToString();
                }
                catch (Exception ex2)
                {
                    try
                    {
                        currentPrice = Convert.ToDecimal(quote.GetProperty("lastPrice").ToString());
                        totalVolume = Convert.ToDecimal(quote.GetProperty("totalVolume").ToString());
                        exchange = "movers";
                    }
                    catch (Exception ex3) 
                    {
                        try
                        {
                            currentPrice = Convert.ToDecimal(quote.GetProperty("regularMarketPrice").ToString());
                            totalVolume = Convert.ToDecimal(quote.GetProperty("regularMarketVolume").ToString());
                            exchange = "movers";
                        }
                        catch (Exception)
                        {
                            Helper.Log(_log, LogLevel.Error, $"{ex3.Message}");
                            return output;
                        }

                    }
                }
            }

            //DateTime previewDate = DateTime.Now.AddDays(-30);
        GetPriceHistory:
            //DateTime previewDate = DateTime.Now.AddDays(days);
            //DateTime previewDate = DateTime.Now.AddMonths(-6);
            if (previewDate.DayOfWeek == DayOfWeek.Saturday)
                previewDate = previewDate/*.AddDays(-1)*/.AddHours(-25);
            else if (previewDate.DayOfWeek == DayOfWeek.Sunday)
                previewDate = previewDate/*.AddDays(-2)*/.AddHours(-49);
            else
                previewDate = previewDate.AddHours(-1);
            //    goto GetPriceHistory;

            //GoBackOneDay:
            //    previewDate = previewDate.AddHours(-48);

            //GetPriceHistory:
            //System.Threading.Thread.Sleep(25);
            //Sleep for 50 milliseconds to avoid throttling
            //results = services.GetPriceHistory(symbol, "day", "2", "minute", 15,
            //        previewDate, DateTime.Now);
            //    results = _services.GetPriceHistory(symbol, "year", "1", "daily", 1,
            //null, null).Result;
            try
            {
                //results = services.GetPriceHistory(symbol, "day", "2", "minute", 15, null, null);
                //results = services.GetPriceHistory(symbol, "day", "2", "minute", 15, previewDate, DateTime.Now);
                results = _services.GetPriceHistory(symbol, "day", "10", "minute", 15, previewDate, DateTime.Now).Result;
                //results = _services.GetPriceHistory(symbol, "day", "10", "minute", 15, null, null).Result;
                //results = _services.GetPriceHistory(symbol, "month", "1", "daily", 1, previewDate, DateTime.Now).Result;
                ser = JsonSerializer.Serialize(results.GetProperty("candles"));
                //if(ser.count() <= 0)
                //{
                //    goto results;
                //}
                candle90 = JsonSerializer.Deserialize<List<TMDInvestment.Models.CandleItems>>(ser);
                candle90 = candle90.OrderBy(x => x.datetime).ToList();
                //if (candle90.Count < 90)
                //{
                //    hours = Math.Truncate(hours * 1.5F);
                //    goto GetPriceHistory;
                //}
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex2.Message}");
            }

            mlPricePredict.Calculate(candle90, ref output);
            //var test = candle90.OrderByDescending(x => x.datetime).ToList();
            float? SMA12 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(12).Average(c => c.close) : 0f;
            float? SMA26 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(26)?.Average(c => c.close) : 0f;
            float? SMA20 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(20)?.Average(c => c.close) : 0f;
            float? SMA21 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(21)?.Average(c => c.close) : 0f;
            float? SMA9 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(9)?.Average(c => c.close) : 0f;
            float? SMA3 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(3)?.Average(c => c.close) : 0f;
            float? SMA10 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(10)?.Average(c => c.close) : 0f;
            float? SMA16 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(16)?.Average(c => c.close) : 0f;
            float? SMA5 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(5)?.Average(c => c.close) : 0f;
            float? SMA8 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(8)?.Average(c => c.close) : 0f;
            float? SMA13 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(13)?.Average(c => c.close) : 0f;
            float? SMA50 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.datetime).Take(50)?.Average(c => c.close) : 0f;

            float? smoothingFactor12 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(12).ToList().Count + 1f));
            float? smoothingFactor26 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(26).ToList().Count + 1f));
            float? smoothingFactor20 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(20).ToList().Count + 1f));
            float? smoothingFactor21 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(21).ToList().Count + 1f));
            float? smoothingFactor9 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(9).ToList().Count + 1f));
            float? smoothingFactor3 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(3).ToList().Count + 1f));
            float? smoothingFactor10 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(10).ToList().Count + 1f));
            float? smoothingFactor16 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(16).ToList().Count + 1f));
            float? smoothingFactor5 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(5).ToList().Count + 1f));
            float? smoothingFactor8 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(8).ToList().Count + 1f));
            float? smoothingFactor13 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(13).ToList().Count + 1f));
            float? smoothingFactor50 = (2f / (candle90.OrderByDescending(x => x.datetime).Take(50).ToList().Count + 1f));

            float? EMA12 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor12) + (SMA12 * (1 - smoothingFactor12)) : 0f;
            float? EMA26 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor26) + (SMA26 * (1 - smoothingFactor26)) : 0f;
            float? EMA20 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor20) + (SMA20 * (1 - smoothingFactor20)) : 0f;
            float? EMA21 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor21) + (SMA21 * (1 - smoothingFactor21)) : 0f;
            float? EMA9 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor9) + (SMA9 * (1 - smoothingFactor9)) : 0f;
            float? EMA3 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor3) + (SMA3 * (1 - smoothingFactor3)) : 0f;
            float? EMA10 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor10) + (SMA10 * (1 - smoothingFactor10)) : 0f;
            float? EMA16 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor16) + (SMA16 * (1 - smoothingFactor16)) : 0f;
            float? EMA5 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor5) + (SMA5 * (1 - smoothingFactor5)) : 0f;
            float? EMA8 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor8) + (SMA8 * (1 - smoothingFactor8)) : 0f;
            float? EMA13 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor13) + (SMA13 * (1 - smoothingFactor13)) : 0f;
            float? EMA50 = (candle90.Count > 0) ? (candle90.OrderByDescending(x => x.datetime).ToList()[0].close * smoothingFactor50) + (SMA50 * (1 - smoothingFactor50)) : 0f;

            var closes = candle90.OrderBy(x => x.datetime)/*.Take(52)*/.Select(y => new MACDClosesDateTime { Price = y.close, Datetime = DateTimeOffset.FromUnixTimeMilliseconds(y.datetime).DateTime }).ToList();

            int fastPeriod = 12; int slowPeriod = 26; int signalPeriod = 9;
            var macdCalculator = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults = macdCalculator.CalculateMacd(closes);

            fastPeriod = 3; slowPeriod = 10; signalPeriod = 16;
            var macdCalculator2 = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults2 = macdCalculator.CalculateMacd(closes);

            fastPeriod = 5; slowPeriod = 13; signalPeriod = 8;
            var macdCalculator3 = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults3 = macdCalculator.CalculateMacd(closes);

            fastPeriod = 9; slowPeriod = 20; signalPeriod = 50;
            var macdCalculator4 = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults4 = macdCalculator.CalculateMacd(closes);

            float? MACDLine = (macdCalculatorResults?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal = (macdCalculatorResults?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram = (macdCalculatorResults?.LastOrDefault()?.Histogram ?? 0);
            float? MACDLine2 = (macdCalculatorResults2?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal2 = (macdCalculatorResults2?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram2 = (macdCalculatorResults2?.LastOrDefault()?.Histogram ?? 0);
            float? MACDLine3 = (macdCalculatorResults3?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal3 = (macdCalculatorResults3?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram3 = (macdCalculatorResults3?.LastOrDefault()?.Histogram ?? 0);
            float? MACDLine4 = (macdCalculatorResults4?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal4 = (macdCalculatorResults4?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram4 = (macdCalculatorResults4?.LastOrDefault()?.Histogram ?? 0);
            //decimal? MACDLine2 = EMA3 - EMA10;
            //decimal? MACDSignal2 = EMA3 - EMA16;
            //decimal? MACDHistogram2 = MACDLine2 - MACDSignal2;
            //decimal? MACDLine3 = EMA5 - EMA8;
            //decimal? MACDSignal3 = EMA5 - EMA13;
            //decimal? MACDHistogram3 = MACDLine3 - MACDSignal3;

            List<decimal?> RSIList = candle90.OrderByDescending(x => x.datetime).Take(14).Select(c => (decimal?)c.close).ToList();
            List<decimal?> gains = new List<decimal?>();
            List<decimal?> losses = new List<decimal?>();

            for (int i = 1; i <= RSIList.Count - 1; i++)
            {
                decimal? change = RSIList[i] - RSIList[i - 1];
                if (change > 0)
                    gains.Add(change);
                else
                    losses.Add(Math.Abs((decimal)change));
            }

            decimal? averageGain = gains.Sum() / 14;
            decimal? averageLoss = losses.Sum() / 14;

            decimal? rs = 0m;
            decimal? rsi = 0m;
            try
            {
                rs = averageGain / averageLoss;
                rsi = 100 - (100 / (1 + rs));
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"RSI calculation error {ex2.Message}");
            }

            //var wmaWeight = new List<decimal>();
            //decimal intCnt = 1;
            //foreach (var item in candle90) {
            //    decimal weight = intCnt / candle90.Count;
            //    wmaWeight.Add(weight);
            //    intCnt++;
            //}
            //var wma = candle90.OrderBy(x => x.datetime).Zip(wmaWeight, (c, d) => c.close * d).ToList();


            //VWAP calculation
            //CandleItems candle = null;
            var candleFirst = candle90.FirstOrDefault();
            var candleLast = candle90.LastOrDefault();
            float? vwap = 0f;
            
            try
            {
                //candle = candle90?.LastOrDefault();
                vwap = (((candleLast?.close + candleLast?.high + candleLast?.low) / 3) * candleLast?.volume) / candleLast?.volume;
                if (vwap is null)
                    vwap = 0f;
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"vwap calculation error {ex.Message}");
            }

            float? ema9ToVwapDiff = 0f;
            try
            {
                ema9ToVwapDiff = Math.Abs((EMA9.Value - vwap.Value) / ((EMA9.Value + vwap.Value) / 2) * 100);
                if(float.IsNaN(ema9ToVwapDiff.Value))
                {
                    ema9ToVwapDiff = 0f;
                }
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"ema9 to vwap diff calculation error {ex2.Message}");
            }

            float? lastPriceToVwapDiff = 0f;
            try
            {
                lastPriceToVwapDiff = Math.Abs(((float)currentPrice - vwap.Value) / ((float)currentPrice + vwap.Value) / 2 * 100);
                if (float.IsNaN(lastPriceToVwapDiff.Value))
                {
                    lastPriceToVwapDiff = 0f;
                }
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"last price to vwap diff calculation error {ex2.Message}");
            }

            float? lastPriceToEMA9Diff = 0f;
            try
            {
                lastPriceToEMA9Diff = Math.Abs(((float)currentPrice - EMA9.Value) / ((float)currentPrice + EMA9.Value) / 2 * 100);
                if (float.IsNaN(lastPriceToEMA9Diff.Value))
                {
                    lastPriceToEMA9Diff = 0f;
                }
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"last price to ema9 diff calculation error {ex2.Message}");
            }

            float? FirstotLastDiff = 0f;
            float? FirstotMiddleDiff = 0f;
            float? MiddleToLastDiff = 0f;
            float? FirstotLastDiffPercent = 0f;
            float? FirstotMiddleDiffPercent = 0f;
            float? MiddleToLastDiffPercent = 0f;
            float? firstPrice = 0f;
            float? middlePrice = 0f;
            float? lastPrice = 0f;
            DateTime? firstDate = null;
            DateTime? middleDate = null;
            DateTime? lastDate = null;


            int middleIndex = candle90.Count / 2;
            CandleItems? candleMiddle = null;

            try
            {
                candleMiddle = candle90.ElementAt(middleIndex);
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"Error occurred while fetching middle candle {ex.Message}");
            }
            
            try
            {
                //first = candleFirst?.close;
                //last = candleLast?.close;
                //middle = candleMiddle?.close;
                firstPrice = candleFirst?.close;
                middlePrice = candleMiddle?.close;
                lastPrice = candleLast?.close;
                FirstotLastDiff = (candleLast?.close - candleFirst?.close);
                FirstotMiddleDiff = (candleMiddle?.close - candleFirst?.close);
                MiddleToLastDiff = (candleLast?.close - candleMiddle?.close);
                FirstotLastDiffPercent = (candleLast?.close - candleFirst?.close) / ((candleLast?.close + candleFirst?.close) / 2) * 100;
                FirstotMiddleDiffPercent = (candleMiddle?.close - candleFirst?.close) / ((candleMiddle?.close + candleFirst?.close) / 2) * 100;
                MiddleToLastDiffPercent = (candleLast?.close - candleMiddle?.close) / ((candleLast?.close + candleMiddle?.close) / 2) * 100;
                firstDate = candleFirst?.time;
                middleDate = candleMiddle?.time;
                lastDate = candleLast?.time;
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"first to last diff calculation error {ex2.Message}");
            }

            int higherCount = 0;
            int lowerCount = 0;
            foreach (var candle1 in candle90)
            {
                if (candle1.opChange > 0)
                {
                    higherCount++;

                }
                else if (candle1.opChange < 0)
                {
                    lowerCount++;
                }
            }
            float? percentHigher = ((float)higherCount / (float)candle90.Count) * 100f;
            float? percentLower = ((float)lowerCount / (float)candle90.Count) * 100f;

            output.Add("Symbol", symbol);
            try
            {
                output.Add("Name", quote.GetProperty(symbol).GetProperty("reference").GetProperty("description").ToString());
            }
            catch (Exception)
            {
                try
                {
                    output.Add("Name", quote.GetProperty("reference").GetProperty("description").ToString());
                }
                catch (Exception ex2)
                {
                    try
                    {
                        output.Add("Name", quote.GetProperty("description").ToString());
                    }
                    catch (Exception ex3)
                    {
                        try
                        {
                            output.Add("Name", quote.GetProperty("shortName").ToString());
                        }
                        catch (Exception)
                        {
                            Helper.Log(_log, LogLevel.Error, $"{ex3.Message}");
                            return null;
                        }

                    }
                }
            }
        results:
            var resultsJson = JsonSerializer.Deserialize<JsonNode>(JsonSerializer.Serialize(quote));
            output.Add("lastPrice", currentPrice);
            output.Add("results", resultsJson);
            output.Add("RSI", rsi);
            output.Add("Exchange", exchange);
            //output.Add("RSIOneHour", RSIOneHour);
            output.Add("EMA26", EMA26);
            output.Add("EMA12", EMA12);
            output.Add("EMA9", EMA9);
            output.Add("EMA3", EMA3);
            output.Add("EMA10", EMA10);
            output.Add("EMA16", EMA16);
            output.Add("EMA5", EMA5);
            output.Add("EMA8", EMA8);
            output.Add("EMA13", EMA13);
            output.Add("SMA26", SMA26);
            output.Add("SMA12", SMA12);
            output.Add("SMA9", SMA9);
            output.Add("SMA3", SMA3);
            output.Add("SMA10", SMA10);
            output.Add("SMA16", SMA16);
            output.Add("SMA5", SMA5);
            output.Add("SMA8", SMA8);
            output.Add("SMA13", SMA13);
            output.Add("SMA20", SMA20);
            output.Add("SMA21", SMA21);
            output.Add("SMA50", SMA50);
            output.Add("EMA20", EMA20);
            output.Add("EMA21", EMA21);
            output.Add("EMA50", EMA50);
            output.Add("MACD", MACDLine);
            output.Add("MACDSignal", MACDSignal);
            output.Add("MACDHistogram", MACDHistogram);
            output.Add("MACD2", MACDLine);
            output.Add("MACDSignal2", MACDSignal2);
            output.Add("MACDHistogram2", MACDHistogram2);
            output.Add("MACD3", MACDLine3);
            output.Add("MACDSignal3", MACDSignal3);
            output.Add("MACDHistogram3", MACDHistogram3);
            output.Add("MACD4", MACDLine4.Value.ToString("F8"));
            output.Add("MACDSignal4", MACDSignal4.Value.ToString("F8"));
            output.Add("MACDHistogram4", MACDHistogram4.Value.ToString("F8"));
            output.Add("VWAP", (float.IsNaN(vwap.Value) ? "0" : vwap.Value.ToString("F8")));
            output.Add("volume", totalVolume);
            output.Add("EMA9TOVWAPDIFF", ema9ToVwapDiff);
            output.Add("LastPriceToVWAPDiff", lastPriceToVwapDiff);
            output.Add("LastPriceToEMA9Diff", lastPriceToEMA9Diff);
            output.Add("FirstToLastDiff", FirstotLastDiff);
            output.Add("FirstToMiddleDiff", FirstotMiddleDiff);
            output.Add("MiddleToLastDiff", MiddleToLastDiff);
            output.Add("FirstotLastDiffPercent", FirstotLastDiffPercent);
            output.Add("FirstotMiddleDiffPercent", FirstotMiddleDiffPercent);
            output.Add("MiddleToLastDiffPercent", MiddleToLastDiffPercent);
            output.Add("FirstPrice", firstPrice);
            output.Add("MiddlePrice", middlePrice);
            output.Add("LastPrice", lastPrice);
            output.Add("FirstDate", firstDate);
            output.Add("MiddleDate", middleDate);
            output.Add("LastDate", lastDate);
            output.Add("lastopChange", candleLast?.opChange ?? 0f);
            output.Add("lastopChangePercent", candleLast?.opPercent ?? 0f);
            output.Add("lastOpen", candleLast?.open ?? 0f);
            output.Add("lastClose", candleLast?.close ?? 0f);
            output.Add("PercentHigher", percentHigher);
            output.Add("PercentLower", percentLower);
            try
            {
                output.Add("SecondtoLast", candle90?[^1]?.open);
                output.Add("ThirdtoLast", candle90?[^2]?.open);
                output.Add("FourthtoLast", candle90?[^3]?.open);
            }
            catch (Exception)
            {

            }
            return output;
        }

        public JsonObject CalculateV2(PublicProduct product)
        {
            coinbaseService = new CoinBaseService(_log, _coinbaseSettings, _factory/*, _helper*/);
            mlPricePredict = new MLPricePredict();
            decimal currentPrice = 0m;
            decimal totalVolume = 0m;
            double hours = -7;
            JsonObject output = new JsonObject();
            List<Coinbase.AdvancedTrade.Models.Public.PublicCandle> candle90 = new List<Coinbase.AdvancedTrade.Models.Public.PublicCandle>();

            currentPrice = Convert.ToDecimal(product.Price);
            totalVolume = Convert.ToDecimal(product.Volume24h);

        //List<Coinbase.AdvancedTrade.Models.Candle> candle90 = coinbaseService.GetPriceHistory(product.ProductId, DateTime.Now.AddDays(-90), DateTime.Now, Granularity.ONE_DAY).OrderByDescending(x => x.StartDate).ToList();
        GetPriceHistory:
            var previewDate = DateTime.Now.AddHours(hours);
            //List<Coinbase.AdvancedTrade.Models.Candle> candle90 = coinbaseService.GetPriceHistory(product.ProductId,
            //    new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0, 0), 
            //    new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 12, 23, 59, 59), 
            //    Granularity.FIFTEEN_MINUTE).OrderByDescending(x => x.StartDate).ToList();
            try
            {
                candle90 = coinbaseService.GetPriceHistoryAsync(product.ProductId,
                    previewDate, DateTime.Now,
                    Granularity.FIFTEEN_MINUTE).Result.OrderBy(x => x.StartDate).ToList();
                if(candle90.Count < 50)
                {
                    hours = Math.Truncate(hours * 1.5F);
                    goto GetPriceHistory;
                }
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex2.Message}");
            }

            mlPricePredict.Calculate(candle90, ref output);
            //var test = candle90.OrderByDescending(x => x.StartDate).ToList();

            decimal? SMA12 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(12).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA20 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(20).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA21 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(21).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA26 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(26).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA9 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(9).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA3 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(3).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA10 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(10).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA16 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(16).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA5 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(5).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA8 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(8).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA13 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(13).Average(c => Convert.ToDecimal(c.Close)) : 0m;
            decimal? SMA50 = (candle90.Count > 0) ? candle90.OrderByDescending(x => x.StartDate).Take(50).Average(c => Convert.ToDecimal(c.Close)) : 0m;

            decimal? smoothingFactor12 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(12).ToList().Count + 1m));
            decimal? smoothingFactor20 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(20).ToList().Count + 1m));
            decimal? smoothingFactor21 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(21).ToList().Count + 1m));
            decimal? smoothingFactor26 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(26).ToList().Count + 1m));
            decimal? smoothingFactor9 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(9).ToList().Count + 1m));
            decimal? smoothingFactor3 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(3).ToList().Count + 1m));
            decimal? smoothingFactor10 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(10).ToList().Count + 1m));
            decimal? smoothingFactor16 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(16).ToList().Count + 1m));
            decimal? smoothingFactor5 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(5).ToList().Count + 1m));
            decimal? smoothingFactor8 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(8).ToList().Count + 1m));
            decimal? smoothingFactor13 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(13).ToList().Count + 1m));
            decimal? smoothingFactor50 = (2m / (candle90.OrderByDescending(x => x.StartDate).Take(50).ToList().Count + 1m));

            decimal? EMA12 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor12) + (SMA12 * (1 - smoothingFactor12)) : 0m;
            decimal? EMA20 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor20) + (SMA20 * (1 - smoothingFactor20)) : 0m;
            decimal? EMA21 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor21) + (SMA21 * (1 - smoothingFactor21)) : 0m;
            decimal? EMA26 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor26) + (SMA26 * (1 - smoothingFactor26)) : 0m;
            decimal? EMA9 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor9) + (SMA9 * (1 - smoothingFactor9)) : 0m;
            decimal? EMA3 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor3) + (SMA3 * (1 - smoothingFactor3)) : 0m;
            decimal? EMA10 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor10) + (SMA10 * (1 - smoothingFactor10)) : 0m;
            decimal? EMA16 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor16) + (SMA16 * (1 - smoothingFactor16)) : 0m;
            decimal? EMA5 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor5) + (SMA5 * (1 - smoothingFactor5)) : 0m;
            decimal? EMA8 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor8) + (SMA8 * (1 - smoothingFactor8)) : 0m;
            decimal? EMA13 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor13) + (SMA13 * (1 - smoothingFactor13)) : 0m;
            decimal? EMA50 = (candle90.Count > 0) ? (Convert.ToDecimal(candle90.OrderByDescending(x => x.StartDate).ToList()[0].Close) * smoothingFactor50) + (SMA50 * (1 - smoothingFactor50)) : 0m;

            var closes = candle90.OrderBy(x => x.StartDate)/*.Take(52)*/.Select(y => new MACDClosesDateTime { Price = (float)Convert.ToDouble(y.Close), Datetime = y.StartDate }).ToList();

            int fastPeriod = 12; int slowPeriod = 26; int signalPeriod = 9;
            var macdCalculator = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults = macdCalculator.CalculateMacd(closes);

            fastPeriod = 3; slowPeriod = 10; signalPeriod = 16;
            var macdCalculator2 = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults2 = macdCalculator.CalculateMacd(closes);

            fastPeriod = 5; slowPeriod = 13; signalPeriod = 8;
            var macdCalculator3 = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults3 = macdCalculator.CalculateMacd(closes);

            fastPeriod = 9; slowPeriod = 20; signalPeriod = 50;
            var macdCalculator4 = new MacdCalculator(fastPeriod, slowPeriod, signalPeriod);
            List<MacdResult> macdCalculatorResults4 = macdCalculator.CalculateMacd(closes);

            float? MACDLine = (macdCalculatorResults?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal = (macdCalculatorResults?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram = (macdCalculatorResults?.LastOrDefault()?.Histogram ?? 0);
            float? MACDLine2 = (macdCalculatorResults2?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal2 = (macdCalculatorResults2?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram2 = (macdCalculatorResults2?.LastOrDefault()?.Histogram ?? 0);
            float? MACDLine3 = (macdCalculatorResults3?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal3 = (macdCalculatorResults3?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram3 = (macdCalculatorResults3?.LastOrDefault()?.Histogram ?? 0);
            float? MACDLine4 = (macdCalculatorResults4?.LastOrDefault()?.MacdLine ?? 0);
            float? MACDSignal4 = (macdCalculatorResults4?.LastOrDefault()?.SignalLine ?? 0);
            float? MACDHistogram4 = (macdCalculatorResults4?.LastOrDefault()?.Histogram ?? 0);
            //decimal? MACDLine2 = EMA3 - EMA10;
            //decimal? MACDSignal2 = EMA3 - EMA16;
            //decimal? MACDHistogram2 = MACDLine2 - MACDSignal2;
            //decimal? MACDLine3 = EMA5 - EMA8;
            //decimal? MACDSignal3 = EMA5 - EMA13;
            //decimal? MACDHistogram3 = MACDLine3 - MACDSignal3;

            List<decimal?> RSIList = candle90.OrderByDescending(x => x.StartDate).Take(14).Select(c => (decimal?)Convert.ToDecimal(c.Close)).ToList();
            List<decimal?> gains = new List<decimal?>();
            List<decimal?> losses = new List<decimal?>();

            for (int i = 1; i <= RSIList.Count - 1; i++)
            {
                decimal? change = RSIList[i] - RSIList[i - 1];
                if (change > 0)
                    gains.Add(change);
                else
                    losses.Add(Math.Abs((decimal)change));
            }

            decimal? averageGain = gains.Sum() / 14;
            decimal? averageLoss = losses.Sum() / 14;

            decimal? rs = 0m;
            decimal? rsi = 0m;
            try
            {
                rs = averageGain / averageLoss;
                rsi = 100 - (100 / (1 + rs));
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"RSI calculation error {ex2.Message}");
            }


            //VWAP calculation
            PublicCandle candle = null;
            float percentHigher = 0f;
            float percentLower = 0f;
            int higherCount = 0;
            int lowerCount = 0;
            decimal? vwap = 0m;

            try
            {
                candle = candle90.LastOrDefault();
                vwap = (((Convert.ToDecimal(candle.Close) + Convert.ToDecimal(candle.High) + Convert.ToDecimal(candle.Low)) / 3) * Convert.ToDecimal(candle.Volume)) / Convert.ToDecimal(candle.Volume);

            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"vwap calculation error {ex.Message}");
            }

            foreach (var candle1 in candle90)
            {
                if (candle1.opChange > 0)
                {
                    higherCount++;

                }
                else if (candle1.opChange < 0)
                {
                    lowerCount++;
                }
            }
            percentHigher = 0f;
            percentLower = 0f;
            percentHigher = ((float)higherCount / (float)candle90.Count) * 100f;
            percentLower = ((float)lowerCount / (float)candle90.Count) * 100f;

            //helper?.CalculatePoints(mover, ref shortCnt, ref longCnt, .08m, true);
            decimal? ema9ToVwapDiff = 0m;
            try
            {
                ema9ToVwapDiff = Math.Abs((EMA9.Value - vwap.Value) / ((EMA9.Value + vwap.Value) / 2) * 100);
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"ema9 to vwap diff calculation error {ex2.Message}");
            }

            decimal? lastPriceToVwapDiff = 0m;
            try
            {
                lastPriceToVwapDiff = Math.Abs((currentPrice - vwap.Value) / ((currentPrice + vwap.Value) / 2) * 100);
                //if (float.IsNaN(lastPriceToVwapDiff.Value))
                //{
                //    lastPriceToVwapDiff = 0f;
                //}
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"last price to vwap diff calculation error {ex2.Message}");
            }

            decimal? lastPriceToEMA9Diff = 0m;
            try
            {
                lastPriceToEMA9Diff = Math.Abs((currentPrice - EMA9.Value) / (currentPrice + EMA9.Value) / 2 * 100);
                //if (float.IsNaN(lastPriceToEMA9Diff.Value))
                //{
                //    lastPriceToEMA9Diff = 0f;
                //}
            }
            catch (Exception ex2)
            {
                Helper.Log(_log, LogLevel.Error, $"last price to ema9 diff calculation error {ex2.Message}");
            }
            output.Add("Symbol", product.ProductId);
            output.Add("Name", product.BaseName);
            output.Add("lastPrice", currentPrice);
            //output.Add("results", resultsJson);
            output.Add("RSI", rsi);
            //output.Add("RSIOneHour", RSIOneHour);
            output.Add("EMA26", EMA26);
            output.Add("EMA12", EMA12);
            output.Add("EMA9", EMA9);
            output.Add("EMA3", EMA3);
            output.Add("EMA10", EMA10);
            output.Add("EMA16", EMA16);
            output.Add("EMA5", EMA5);
            output.Add("EMA8", EMA8);
            output.Add("EMA13", EMA13);
            output.Add("SMA26", SMA26);
            output.Add("SMA12", SMA12);
            output.Add("SMA9", SMA9);
            output.Add("SMA3", SMA3);
            output.Add("SMA10", SMA10);
            output.Add("SMA16", SMA16);
            output.Add("SMA5", SMA5);
            output.Add("SMA8", SMA8);
            output.Add("SMA13", SMA13);
            output.Add("SMA20", SMA20);
            output.Add("SMA21", SMA21);
            output.Add("SMA50", SMA50);
            output.Add("EMA20", EMA20);
            output.Add("EMA21", EMA21);
            output.Add("EMA50", EMA50);
            output.Add("MACD", MACDLine.Value.ToString("F8"));
            output.Add("MACDSignal", MACDSignal.Value.ToString("F8"));
            output.Add("MACDHistogram", MACDHistogram.Value.ToString("F8"));
            output.Add("MACD2", MACDLine.Value.ToString("F8"));
            output.Add("MACDSignal2", MACDSignal2.Value.ToString("F8"));
            output.Add("MACDHistogram2", MACDHistogram2.Value.ToString("F8"));
            output.Add("MACD3", MACDLine3.Value.ToString("F8"));
            output.Add("MACDSignal3", MACDSignal3.Value.ToString("F8"));
            output.Add("MACDHistogram3", MACDHistogram3.Value.ToString("F8"));
            output.Add("MACD4", MACDLine4.Value.ToString("F8"));
            output.Add("MACDSignal4", MACDSignal4.Value.ToString("F8"));
            output.Add("MACDHistogram4", MACDHistogram4.Value.ToString("F8"));
            output.Add("VWAP", ((vwap != null && vwap.HasValue) ? vwap.Value.ToString("F8") : "0"));
            output.Add("volume", totalVolume);
            output.Add("EMA9TOVWAPDIFF", ema9ToVwapDiff);
            output.Add("LastPriceToVWAPDiff", lastPriceToVwapDiff);
            output.Add("LastPriceToEMA9Diff", lastPriceToEMA9Diff);
            output.Add("lastopChange", candle?.opChange ?? 0f);
            output.Add("lastopChangePercent", candle?.opPercent ?? 0f);
            output.Add("lastOpen", candle?.Open ?? 0f);
            output.Add("lastClose", candle?.Close ?? 0f);
            output.Add("PercentHigher", percentHigher);
            output.Add("PercentLower", percentLower);
            try
            {
                output.Add("SecondtoLast", candle90?[^1]?.Open);
                output.Add("ThirdtoLast", candle90?[^2]?.Open);
                output.Add("FourthtoLast", candle90?[^3]?.Open);
            }
            catch (Exception)
            {

            }
            return output;
        }

        public dynamic CalculateV2(string symbol, XElement quote)
        {
            //services = new SchwabServices(_log, _settings, _factory);
            decimal? currPrice = null;
            decimal currentPrice = 0m;
            symbol = (symbol.ToLower().Contains("vix") && !symbol.ToLower().Contains("$")) ? "$" + symbol : symbol;
            symbol = (symbol.ToLower().Contains("spx") && !symbol.ToLower().Contains("$")) ? "$" + symbol : symbol;
            try
            {
                currPrice = Convert.ToDecimal(quote?.Element("QuoteData")?.Element("All")?.Element("lastTrade")?.Value?.ToString());
                if (currPrice.Value <= 0)
                {
                    return quote;
                }
                currentPrice = currPrice.Value;
            }
            catch (Exception)
            {
                var checkError = quote.Element("Messages").Value.ToString();
                if (checkError != null && !string.IsNullOrEmpty(checkError))
                {
                    return quote;
                }
            }
            var results = _services.GetPriceHistory(symbol, "month", "1", "daily", 1, DateTime.Now.AddDays(-90), DateTime.Now).Result;//.ToList();
            //https://api.schwabapi.com/marketdata/v1/pricehistory?symbol=AAPL&periodType=day&period=10&frequencyType=minute&frequency=30
            var resultsDaily = _services.GetPriceHistory(symbol, "day", "1", "minute", 30, null, null).Result;
            List<TMDInvestment.Models.CandleItems> candle90 = new List<TMDInvestment.Models.CandleItems>();
            List<TMDInvestment.Models.CandleItems> candleDaily = new List<TMDInvestment.Models.CandleItems>();
            try
            {
                var ser = JsonSerializer.Serialize(results.GetProperty("candles"));
                var ser2 = JsonSerializer.Serialize(resultsDaily.GetProperty("candles"));
                candle90 = JsonSerializer.Deserialize<List<TMDInvestment.Models.CandleItems>>(ser);
                candleDaily = JsonSerializer.Deserialize<List<TMDInvestment.Models.CandleItems>>(ser2);
                candle90 = candle90.OrderByDescending(x => x.datetime).ToList();
                candleDaily = candleDaily.OrderByDescending(x => x.datetime).ToList();
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex.Message}");
            }
            //var candle60 = candle90.Take(60).ToList();
            var candle30 = candle90.Take(30).ToList();
            var candle26 = candle90.Take(26).ToList();
            var candle14 = candle90.Take(14).ToList();
            var candle12 = candle90.Take(12).ToList();
            var candle9 = candle90.Take(9).ToList();
            var candle3 = candle90.Take(3).ToList();
            var candle10 = candle90.Take(10).ToList();
            var candle16 = candle90.Take(16).ToList();
            var candle5 = candle90.Take(5).ToList();
            var candle13 = candle90.Take(13).ToList();

            var candle30LastFirst = candle30.OrderBy(x => x.datetime).ToList();
            var candle26LastFirst = candle26.OrderBy(x => x.datetime).ToList();
            var candle14LastFirst = candle14.OrderBy(x => x.datetime).ToList();
            var candle12LastFirst = candle12.OrderBy(x => x.datetime).ToList();
            var candle9LastFirst = candle9.OrderBy(x => x.datetime).ToList();
            var candle3LastFirst = candle3.OrderBy(x => x.datetime).ToList();
            var candle10LastFirst = candle10.OrderBy(x => x.datetime).ToList();
            var candle16LastFirst = candle16.OrderBy(x => x.datetime).ToList();
            var candle5LastFirst = candle5.OrderBy(x => x.datetime).ToList();
            var candle13LastFirst = candle13.OrderBy(x => x.datetime).ToList();
            var candleOneHourLastFirst = candleDaily.OrderBy(x => x.datetime).ToList();

            decimal WMA30 = 0m;
            decimal WMA26 = 0m;
            decimal WMA12 = 0m;
            decimal WMA9 = 0m;
            decimal WMA3 = 0m;
            decimal WMA10 = 0m;
            decimal WMA16 = 0m;
            decimal WMA5 = 0m;
            decimal WMA13 = 0m;

            decimal wmaPre30 = 0m;
            decimal wmaPre26 = 0m;
            decimal wmaPre12 = 0m;
            decimal wmaPre9 = 0m;
            decimal wmaPre3 = 0m;
            decimal wmaPre10 = 0m;
            decimal wmaPre16 = 0m;
            decimal wmaPre5 = 0m;
            decimal wmaPre13 = 0m;

            decimal N30 = 0m;
            decimal N26 = 0m;
            decimal N12 = 0m;
            decimal N9 = 0m;
            decimal N3 = 0m;
            decimal N10 = 0m;
            decimal N16 = 0m;
            decimal N5 = 0m;
            decimal N13 = 0m;

            decimal P30 = 0m;
            decimal P26 = 0m;
            decimal P12 = 0m;
            decimal P9 = 0m;
            decimal P3 = 0m;
            decimal P10 = 0m;
            decimal P16 = 0m;
            decimal P5 = 0m;
            decimal P13 = 0m;

            decimal SMA30 = 0m;
            decimal SMA26 = 0m;
            decimal SMA12 = 0m;
            decimal SMA9 = 0m;
            decimal SMA3 = 0m;
            decimal SMA10 = 0m;
            decimal SMA16 = 0m;
            decimal SMA5 = 0m;
            decimal SMA13 = 0m;

            decimal smaPre30 = 0m;
            decimal smaPre26 = 0m;
            decimal smaPre12 = 0m;
            decimal smaPre9 = 0m;
            decimal smaPre3 = 0m;
            decimal smaPre10 = 0m;
            decimal smaPre16 = 0m;
            decimal smaPre5 = 0m;
            decimal smaPre13 = 0m;

            decimal FC30 = candle30LastFirst.Count;
            decimal FC26 = candle26LastFirst.Count;
            decimal FC12 = candle12LastFirst.Count;
            decimal FC9 = candle9LastFirst.Count;
            decimal FC3 = candle3LastFirst.Count;
            decimal FC10 = candle10LastFirst.Count;
            decimal FC16 = candle16LastFirst.Count;
            decimal FC5 = candle5LastFirst.Count;
            decimal FC13 = candle13LastFirst.Count;

            decimal VWAP = 0;

            decimal EMA30 = 0m;
            decimal EMA26 = 0m;
            decimal EMA12 = 0m;
            decimal EMA9 = 0m;
            decimal EMA3 = 0m;
            decimal EMA10 = 0m;
            decimal EMA16 = 0m;
            decimal EMA5 = 0m;
            decimal EMA13 = 0m;

            decimal smoothingFactor30 = (2m / ((decimal)candle30LastFirst.Count + 1m));
            decimal smoothingFactor26 = (2m / ((decimal)candle26LastFirst.Count + 1m));
            decimal smoothingFactor12 = (2m / ((decimal)candle12LastFirst.Count + 1m));
            decimal smoothingFactor9 = (2m / ((decimal)candle9LastFirst.Count + 1m));
            decimal smoothingFactor3 = (2m / ((decimal)candle3LastFirst.Count + 1m));
            decimal smoothingFactor10 = (2m / ((decimal)candle10LastFirst.Count + 1m));
            decimal smoothingFactor16 = (2m / ((decimal)candle16LastFirst.Count + 1m));
            decimal smoothingFactor5 = (2m / ((decimal)candle5LastFirst.Count + 1m));
            decimal smoothingFactor13 = (2m / ((decimal)candle13LastFirst.Count + 1m));

            decimal MACD = 0m;
            decimal MACDSignal = 0m;
            decimal MACDHistogram = 0m;
            decimal MACDDD = 0m;
            decimal MACDSignalDD = 0m;
            decimal MACDHistogramDD = 0m;
            decimal MACDDD2 = 0m;
            decimal MACDSignalDD2 = 0m;
            decimal MACDHistogramDD2 = 0m;

            decimal RSI14 = 0m;
            decimal RSIOneHour = 0m;
            decimal close = 0m;
            decimal avgUp = 0m;
            decimal avgDown = 0m;
            decimal avgUpTotal = 0m;
            decimal avgDownTotal = 0m;
            decimal volume = 0m;

            for (int i = 0; i < candle30LastFirst.Count; i++)
            {
                N30 += (i + 1);
            }
            for (int i = 0; i < candle26LastFirst.Count; i++)
            {
                N26 += (i + 1);
            }
            for (int i = 0; i < candle12LastFirst.Count; i++)
            {
                N12 += (i + 1);
            }
            for (int i = 0; i < candle9LastFirst.Count; i++)
            {
                N9 += (i + 1);
            }
            for (int i = 0; i < candle3LastFirst.Count; i++)
            {
                N3 += (i + 1);
            }
            for (int i = 0; i < candle10LastFirst.Count; i++)
            {
                N10 += (i + 1);
            }
            for (int i = 0; i < candle16LastFirst.Count; i++)
            {
                N16 += (i + 1);
            }
            for (int i = 0; i < candle5LastFirst.Count; i++)
            {
                N5 += (i + 1);
            }
            for (int i = 0; i < candle13LastFirst.Count; i++)
            {
                N13 += (i + 1);
            }
            for (int i = 0; i < candle30LastFirst.Count; i++)
            {
                decimal wmmP30 = Convert.ToDecimal(candle30LastFirst[i].close);
                P30 = (wmmP30 * (i + 1));
                wmaPre30 += P30;
                decimal smaP30 = Convert.ToDecimal(candle30LastFirst[i].close);
                smaPre30 += smaP30;
            }
            for (int i = 0; i < candle26LastFirst.Count; i++)
            {
                decimal wmmP26 = Convert.ToDecimal(candle26LastFirst[i].close);
                P26 = (wmmP26 * (i + 1));
                wmaPre26 += P26;
                decimal smaP26 = Convert.ToDecimal(candle26LastFirst[i].close);
                smaPre26 += smaP26;
            }
            for (int i = 0; i < candle12LastFirst.Count; i++)
            {
                decimal wmmP12 = Convert.ToDecimal(candle12LastFirst[i].close);
                P12 = (wmmP12 * (i + 1));
                wmaPre12 += P12;
                decimal smaP12 = Convert.ToDecimal(candle12LastFirst[i].close);
                smaPre12 += smaP12;
            }
            for (int i = 0; i < candle9LastFirst.Count; i++)
            {
                decimal wmmP9 = Convert.ToDecimal(candle9LastFirst[i].close);
                P9 = (wmmP9 * (i + 1));
                wmaPre9 += P9;
                decimal smaP9 = Convert.ToDecimal(candle9LastFirst[i].close);
                smaPre9 += smaP9;
            }
            for (int i = 0; i < candle3LastFirst.Count; i++)
            {
                decimal wmmP3 = Convert.ToDecimal(candle3LastFirst[i].close);
                P3 = (wmmP3 * (i + 1));
                wmaPre3 += P3;
                decimal smaP3 = Convert.ToDecimal(candle3LastFirst[i].close);
                smaPre3 += smaP3;
            }
            for (int i = 0; i < candle10LastFirst.Count; i++)
            {
                decimal wmmP10 = Convert.ToDecimal(candle10LastFirst[i].close);
                P10 = (wmmP10 * (i + 1));
                wmaPre10 += P10;
                decimal smaP10 = Convert.ToDecimal(candle10LastFirst[i].close);
                smaPre10 += smaP10;
            }
            for (int i = 0; i < candle16LastFirst.Count; i++)
            {
                decimal wmmP16 = Convert.ToDecimal(candle16LastFirst[i].close);
                P16 = (wmmP16 * (i + 1));
                wmaPre16 += P16;
                decimal smaP16 = Convert.ToDecimal(candle16LastFirst[i].close);
                smaPre16 += smaP16;
            }
            for (int i = 0; i < candle5LastFirst.Count; i++)
            {
                decimal wmmP5 = Convert.ToDecimal(candle5LastFirst[i].close);
                P5 = (wmmP5 * (i + 1));
                wmaPre5 += P5;
                decimal smaP5 = Convert.ToDecimal(candle5LastFirst[i].close);
                smaPre5 += smaP5;
            }
            for (int i = 0; i < candle13LastFirst.Count; i++)
            {
                decimal wmmP13 = Convert.ToDecimal(candle13LastFirst[i].close);
                P13 = (wmmP13 * (i + 1));
                wmaPre13 += P13;
                decimal smaP13 = Convert.ToDecimal(candle13LastFirst[i].close);
                smaPre13 += smaP13;
            }
            foreach (var item in candle14LastFirst)
            {
                if (close > 0)
                    if (close > Convert.ToDecimal(item.close))
                    {
                        //avgDown += Convert.ToDecimal(item.close);
                        avgDown += Math.Abs(((close - Convert.ToDecimal(item.close)) / ((close + Convert.ToDecimal(item.close)) / 2)) * 100);
                        avgDownTotal++;
                    }
                    else
                    {
                        //avgUp += Convert.ToDecimal(item.close);
                        avgUp += Math.Abs(((close - Convert.ToDecimal(item.close)) / ((close + Convert.ToDecimal(item.close)) / 2)) * 100);
                        avgUpTotal++;
                    }
                close = Convert.ToDecimal(item.close);
            }
            try
            {
                avgDown = (avgDown / avgDownTotal);
                avgUp = (avgUp / avgUpTotal);
                RSI14 = 100 - 100 / (1 + (avgUp / avgDown));
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex.Message}. Indicies Calculator RSI");
            }
            close = 0;
            avgUp = 0;
            avgDown = 0;
            avgUpTotal = 0;
            avgDownTotal = 0;
            foreach (var item in candleOneHourLastFirst)
            {
                if (close > 0)
                    if (close > Convert.ToDecimal(item.close))
                    {
                        //avgDown += Convert.ToDecimal(item.Close);
                        avgDown += Math.Abs(((close - Convert.ToDecimal(item.close)) / ((close + Convert.ToDecimal(item.close)) / 2)) * 100);
                        avgDownTotal++;
                    }
                    else
                    {
                        //avgUp += Convert.ToDecimal(item.Close);
                        avgUp += Math.Abs(((close - Convert.ToDecimal(item.close)) / ((close + Convert.ToDecimal(item.close)) / 2)) * 100);
                        avgUpTotal++;
                    }
                close = Convert.ToDecimal(item.close);
            }
            try
            {
                avgDown = (avgDown / avgDownTotal);
                avgUp = (avgUp / avgUpTotal);
                RSIOneHour = 100 - 100 / (1 + (avgUp / avgDown));
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex.Message}. Indicies Calculator RSI");
            }
            try
            {
                WMA30 = (wmaPre30 / N30);
                WMA26 = (wmaPre26 / N26);
                WMA12 = (wmaPre12 / N12);
                WMA9 = (wmaPre9 / N9);
                WMA3 = (wmaPre3 / N3);
                WMA10 = (wmaPre10 / N10);
                WMA16 = (wmaPre16 / N16);
                WMA5 = (wmaPre5 / N5);
                WMA13 = (wmaPre13 / N13);

                SMA30 = (smaPre30 / FC30);
                SMA26 = (smaPre26 / FC26);
                SMA12 = (smaPre12 / FC12);
                SMA9 = (smaPre9 / FC9);
                SMA3 = (smaPre3 / FC3);
                SMA10 = (smaPre10 / FC10);
                SMA16 = (smaPre16 / FC16);
                SMA5 = (smaPre5 / FC5);
                SMA13 = (smaPre13 / FC13);
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex.Message}. WMA/SMA RSI");
            }
            try
            {
                //int index = (candle30.Count() - 1);
                VWAP = (Convert.ToDecimal(quote?.Element("QuoteData")?.Element("All")?.Element("high")?.Value?.ToString()) +
                Convert.ToDecimal(quote?.Element("QuoteData")?.Element("All")?.Element("low")?.Value?.ToString()) +
                Convert.ToDecimal(quote?.Element("QuoteData")?.Element("All")?.Element("lastTrade")?.Value?.ToString())) / 3;
                volume = Convert.ToInt64(quote?.Element("QuoteData")?.Element("All")?.Element("totalVolume")?.Value?.ToString());
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex.Message}. VWAP");
            }
            //EMA = (Today's Value * Multiplier) + Yesterday's EMA *(1 - Multiplier)
            //You can then use the SMA from the previous day as the first EMA for yesterday.
            try
            {
                EMA30 = (Convert.ToDecimal(candle30[0].close) * smoothingFactor30) + (SMA30) * (1 - smoothingFactor30);
                EMA26 = (Convert.ToDecimal(candle26[0].close) * smoothingFactor26) + (SMA26) * (1 - smoothingFactor26);
                EMA12 = (Convert.ToDecimal(candle12[0].close) * smoothingFactor12) + (SMA12) * (1 - smoothingFactor12);
                EMA9 = (Convert.ToDecimal(candle9[0].close) * smoothingFactor9) + (SMA9) * (1 - smoothingFactor9);
                EMA3 = (Convert.ToDecimal(candle3[0].close) * smoothingFactor3) + (SMA3) * (1 - smoothingFactor3);
                EMA10 = (Convert.ToDecimal(candle10[0].close) * smoothingFactor10) + (SMA10) * (1 - smoothingFactor10);
                EMA16 = (Convert.ToDecimal(candle16[0].close) * smoothingFactor16) + (SMA16) * (1 - smoothingFactor16);
                EMA5 = (Convert.ToDecimal(candle5[0].close) * smoothingFactor5) + (SMA5) * (1 - smoothingFactor5);
                EMA13 = (Convert.ToDecimal(candle13[0].close) * smoothingFactor13) + (SMA13) * (1 - smoothingFactor13);
            }
            catch (Exception ex)
            {
                Helper.Log(_log, LogLevel.Error, $"{ex.Message}. EMA");
            }

            MACD = EMA12 - EMA26;
            MACDSignal = EMA9 - EMA12;
            MACDHistogram = MACD - MACDSignal;
            MACDDD = EMA10 - EMA3;
            MACDSignalDD = EMA16 - EMA10;
            MACDHistogramDD = MACDDD - MACDSignalDD;
            MACDDD2 = EMA13 - EMA5;
            MACDSignalDD2 = EMA9 - EMA13;
            MACDHistogramDD2 = MACDDD2 - MACDSignalDD2;

            JsonObject output = new JsonObject();
            output.Add("Symbol", symbol);
            output.Add("Name", quote.Element("QuoteData").Element("All").Element("companyName").Value.ToString());
            output.Add("lastPrice", currentPrice);
            output.Add("results", quote.Value.ToString());
            output.Add("RSI", RSI14);
            output.Add("RSIOneHour", RSIOneHour);
            output.Add("SMA30", SMA30);
            output.Add("EMA30", EMA30);
            output.Add("WMA30", WMA30);
            output.Add("EMA26", EMA26);
            output.Add("EMA12", EMA12);
            output.Add("EMA9", EMA9);
            output.Add("EMA3", EMA3);
            output.Add("EMA10", EMA10);
            output.Add("EMA16", EMA16);
            output.Add("EMA5", EMA5);
            output.Add("EMA13", EMA13);
            output.Add("SMA26", SMA26);
            output.Add("SMA12", SMA12);
            output.Add("SMA9", SMA9);
            output.Add("SMA3", SMA3);
            output.Add("SMA10", SMA10);
            output.Add("SMA16", SMA16);
            output.Add("SMA5", SMA5);
            output.Add("SMA13", SMA13);
            output.Add("WMA26", WMA26);
            output.Add("WMA12", WMA12);
            output.Add("WMA9", WMA9);
            output.Add("WMA3", WMA3);
            output.Add("WMA10", WMA10);
            output.Add("WMA16", WMA16);
            output.Add("WMA5", WMA5);
            output.Add("WMA13", WMA13);
            output.Add("MACD", MACD);
            output.Add("MACDSignal", MACDSignal);
            output.Add("MACDHistogram", MACDHistogram);
            output.Add("MACDDD", MACDDD);
            output.Add("MACDSignalDD", MACDSignalDD);
            output.Add("MACDHistogramDD", MACDHistogramDD);
            output.Add("MACDDD2", MACDDD2);
            output.Add("MACDSignalDD2", MACDSignalDD2);
            output.Add("MACDHistogramDD2", MACDHistogramDD2);
            output.Add("VWAP", VWAP);
            output.Add("volume", volume);
            output.Add("SMACount", candle30.Count());
            return output;
        }
    }
}
