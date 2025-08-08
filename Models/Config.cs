using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Inter
{
    public class Config
    {
        [BsonId]
        public ObjectId BdId { get; set; }

        public string BotToken { get; set; } = "Your Bot Token";

        public long TgChatId { get; set; } = 0; //Your TgChatId

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]

        public DateTime LastLaunch { get; set; } = DateTime.Now;

        public int TimeToNextSearch { get; set; } = 24;
    }
}