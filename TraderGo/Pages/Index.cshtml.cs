using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using TMD.Database.Connect.Managers;
using TMD.PricePrediction;
using TMD.Services.Service;
using TMDInvestments.Context;
using TMDInvestments.Models;
using TMDInvestments.Services;

namespace TraderGo.Pages
{
    public class IndexModel : PageModelBase
    {
        private readonly ILogger<IndexModel> _logger;
        //HttpClient _httpClient;
        private readonly SchwabSettings? _settings;
        private readonly IHttpClientFactory? _factory;
        SchwabServices? services;
        [BindProperty]
        public dynamic? Markets { get; set; }
        public dynamic? Movers { get; set; }
        [BindProperty]
        public dynamic? GainersandLosers { get; set; }
        Manager _marketMgr;
        //Manager _NewsMgr;
        TraderGoService? _traderGoService;
        Helper? _helper = null;

        public IndexModel(IOptions<ConnectionSettings> connectionSettings, IOptions<ConnectionSettings2> connectionSettings2, IOptions<MailSettings> mailSettings, IOptions<SchwabSettings> settings, IOptions<yfapiSettings> yfapiSettings, IHttpClientFactory factory, ILogger<IndexModel> logger, IDbContextFactory<TmdContext> contextFactory) //: base(connectionSettings,connectionSettings2, mailSettings)
        {
            _logger = logger;
            //_httpClient = factory.CreateClient();
            _settings = settings.Value;
            _factory = factory;
            _marketMgr = new Manager(connectionSettings?.Value?.Connection, "",null);
            //_NewsMgr = new Manager(connectionSettings2?.Value?.Connection, "", _logger);
            _helper = new Helper(_logger, null, null, null, contextFactory, _factory);
            services = new SchwabServices(_logger, _settings, _factory, contextFactory);
            _traderGoService = new TraderGoService(yfapiSettings.Value,_logger, services, _helper,  _factory, false, contextFactory);
            
        }

        public override IActionResult Execute()
        {
            //Markets = _marketMgr.GetMarkets();
            //GainersandLosers = _marketMgr.GetGainersandLosers();
            //Markets = JsonArray.Create(_traderGoService.GetMarkets());
            Markets = _traderGoService?.GetMarkets();
            GainersandLosers = _traderGoService?.GetGainersandLosers(false);
            //Movers = services.GetMovers("$SPX");
            TmdContext ctx = new TmdContext();
            var stockTracker = ctx?.StockTracker2.ToList();
            return null;
        }
    }
}