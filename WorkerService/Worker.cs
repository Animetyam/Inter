using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading;
using System.Threading.Tasks;
using Serilog;

namespace Inter
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Начало проверки новых контрактов");
            int hoursToNextApiCheck = 10000;
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Mongo.GetCurrentConfig();
                    if (hoursToNextApiCheck >= Program.CurrentConfig.TimeToNextSearch)
                    {
                        foreach (var item in Program.CurrentSearchConf.SearchingAgencies)
                        {
                            List<Awards> contractsForCheck = await UsaSpendingApi.CheckUsaSpending(item.Key);
                            List<Awards> contractsForMessage = await Mongo.CheckDataBase(contractsForCheck);
                            if (contractsForMessage.Count > 0)
                            {
                                await TGbot.SendMessage(contractsForMessage);
                                _logger.LogInformation($"Найдено {contractsForMessage.Count} новых контрактов");
                            }
                            else
                            {
                                _logger.LogInformation("Новых контрактов не найдено");
                            }
                            await Task.Delay(1000);
                        }
                        hoursToNextApiCheck = 0;
                        _logger.LogInformation("Успешное окончание проверки");
                    }
                    else
                    {
                        hoursToNextApiCheck++;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                }
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}