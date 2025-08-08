using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Inter.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public static List<FundingAgency> NewAgencies = new List<FundingAgency>();

        public static List<string> ForDelete = new List<string>();

        [Route("/")]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                await Mongo.GetCurrentConfig();
                ViewBag.AppConf = Program.CurrentConfig;
                ViewBag.Search = new List<string>(Program.CurrentSearchConf.SearchingAgencies.Keys);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return View("Homepage");
        }

        [Route("ChangeSearchConfig")]
        [HttpGet]
        public IActionResult ChangeSearchConfig()
        {
            return View("Error"); 
        }

        [Route("ChangeSearchConfig")]
        [HttpPost]
        public async Task<IActionResult> ChangeSearchConfig(string searchText)
        {
            List<string> res = new List<string>();
            try
            {
                List<FundingAgency> agencies = await UsaSpendingApi.FindAgency(searchText);
                NewAgencies = agencies;
                foreach (var item in agencies)
                {
                    res.Add(item.SubTierAgency[1].Replace(' ', '_'));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return RedirectToAction("FoundedAgencies", new { fagencies = res});
        }

        [Route("DeleteAgencies")]
        [HttpGet]
        public async Task<IActionResult> DeleteAgencies()
        {
            try
            {
                await Mongo.GetCurrentConfig();
                List<string> agencies = new List<string>(Program.CurrentSearchConf.SearchingAgencies.Keys);
                for (int i = 0; i < agencies.Count; i++)
                {
                    agencies[i] = agencies[i].Replace(' ', '_');
                }
                ViewBag.Agency = agencies;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return View("Deletion");
        }

        [Route("DeleteAgencies")]
        [HttpPost]
        public IActionResult DeleteAgenciesConfirm(List<string> agency)
        {
            try
            {
                List<string> newAgen = new List<string>();
                foreach (var item in agency)
                {
                    newAgen.Add(item.Replace('_', ' ').Remove(item.Length-1));
                }
                ViewBag.Agency = newAgen;
                ForDelete = newAgen;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return View("Confirm1");
        }

        public async Task<IActionResult> FullDelete()
        {
            try
            {
                await Mongo.GetCurrentConfig();
                ApiConfig newConf = Program.CurrentSearchConf;
                foreach (var item in ForDelete)
                {
                    newConf.SearchingAgencies.Remove(item);
                }
                await Mongo.ChangeCurrentApiConfig(newConf);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return RedirectToAction("Index");
        }

        [Route("ChangeSearchConfig/FoundedAgencies")]
        [HttpGet]
        public IActionResult FoundedAgencies(List<string> fagencies)
        {
            ViewBag.Agency = fagencies;
            return View("Search1");
        }

        [Route("ChangeSearchConfig/FoundedAgencies")]
        [HttpPost]
        public async Task<IActionResult> AddAgencies(List<string> agency)
        {
            try
            {
                List<FundingAgency> newAgencies = new List<FundingAgency>();
                foreach (var item in agency)
                {
                    foreach (var agent in NewAgencies)
                    {
                        if (agent.SubTierAgency.Contains(item.Replace('_', ' ')))
                        {
                            newAgencies.Add(agent);
                        }
                    }
                }
                List<string> newAgent = await Mongo.AddNewAgencies(newAgencies);
                foreach (var item in newAgent)
                {
                        List<Awards> awards = await UsaSpendingApi.CheckUsaSpending(item);
                        await Mongo.CheckDataBase(awards);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return RedirectToAction("Index");
        }

        [Route("/")]
        [HttpPost]
        public async Task<IActionResult> ChangeAppConf(string botToken, string chatId, string timeToStart)
        {
            try
            {
                Config newConf = Program.CurrentConfig;
                if (botToken == null && chatId == null && timeToStart == null)
                {
                    ViewBag.AppConf = Program.CurrentConfig;
                    ViewBag.Search = new List<string>(Program.CurrentSearchConf.SearchingAgencies.Keys);
                    return View("HomePage");
                }
                if (botToken != null)
                {
                    newConf.BotToken = botToken;
                }
                if (chatId != null)
                {
                    newConf.TgChatId = Convert.ToInt64(chatId);
                }
                if (timeToStart != null)
                {
                    newConf.TimeToNextSearch = Convert.ToInt32(timeToStart);
                }
                Program.CurrentConfig = newConf;
                await Mongo.ChangeCurrentConfig(newConf);
                ViewBag.AppConf = Program.CurrentConfig;
                ViewBag.Search = new List<string>(Program.CurrentSearchConf.SearchingAgencies.Keys);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
            return View("Homepage");
        }
    }
}