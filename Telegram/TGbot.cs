using Telegram.Bot;
using Telegram.Bot.Types;

namespace Inter
{
    public class TGbot
    {
        public static TelegramBotClient Super_botClient = new TelegramBotClient(Program.CurrentConfig.BotToken);
        public static long ChatId = Program.CurrentConfig.TgChatId;
        public static async Task SendMessage(List<Awards> newContracts)
        {
            string message;
            if (newContracts.Count > 1)
            {
                message = "Найдены новые конртакты!\n";
                for (int i = 0; i < newContracts.Count; i++)
                {
                    message = message +
                    $"<a href='{Program.CurrentSearchConf.LinkOnAwardDefault}{newContracts[i].LinkOnAward}'>{newContracts[i].RecipientName}</a>" +
                    $"\nПоиск контрактов происходил для - {newContracts[i].FundingSubAgency};" +
                    $"\nРазмер вознаграждения, $ - {newContracts[i].AwardAmount.ToString("### ### ###")};" +
                    $"\nДлительность контракта: {newContracts[i].StartDate.ToString("dd.MM.yyyy")} - {newContracts[i].EndDate.ToString("dd.MM.yyyy")}" +
                    $"\nНаграждаемое агенство - {newContracts[i].AwardingAgency};" +
                    $"\nНаграждаемое субагенство - {newContracts[i].AwardingSubAgency};" +
                    //$"\nContract Award Type - {newContracts[0].ContractAwardType}, " +
                    $"\nФинансирующее агентство - {newContracts[i].FundingAgency};" +
                    //$"\nФинансирующее субагентство - {newContracts[i].FundingSubAgency};" +
                    $"\nКраткое описание - {newContracts[i].Description}";
                    Console.WriteLine(message);
                    Message pollMessage = await Super_botClient.SendTextMessageAsync(chatId: ChatId, text: message, parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
                    message = "";
                    await Task.Delay(10000);
                }
            }
            else
            {
                message = $"Найден новый конракт!" +
                    $"\n<a href='{Program.CurrentSearchConf.LinkOnAwardDefault}{newContracts[0].LinkOnAward}'>{newContracts[0].RecipientName}</a>" +
                    $"\nПоиск контрактов происходил для - {newContracts[0].FundingSubAgency};" +
                    $"\nДлительность контракта: {newContracts[0].StartDate.ToString("dd.MM.yyyy")} - {newContracts[0].EndDate.ToString("dd.MM.yyyy")}" +
                    $"\nРазмер вознаграждения - {newContracts[0].AwardAmount};" +
                    $"\nНаграждаемое агенство - {newContracts[0].AwardingAgency};" +
                    $"\nНаграждаемое субагенство - {newContracts[0].AwardingSubAgency};" +
                    //$"\nContract Award Type - {newContracts[0].ContractAwardType}, " +
                    $"\nФинансирующее агентство - {newContracts[0].FundingAgency};" +
                   // $"\nФинансирующее субагентство - {newContracts[0].FundingSubAgency};" +
                    $"\nКраткое описание - {newContracts[0].Description}";
                Message pollMessage = await Super_botClient.SendTextMessageAsync(chatId: ChatId, text: message, parseMode: Telegram.Bot.Types.Enums.ParseMode.Html);
            }
        }
    }
}