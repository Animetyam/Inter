using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Inter
{
	public class ApiConfig
	{
        [BsonId]
        public ObjectId BdId { get; set; }

        public Dictionary<string, ObjectId> SearchingAgencies { get; set; } = new Dictionary<string, ObjectId>();

        public string LinkOnAwardDefault { get; set; } = "https://www.usaspending.gov/award/";

        public string LinkForApiSearch { get; set; } = "https://api.usaspending.gov";

        public bool IsFullDbDownload { get; set; } = false;
    }
}

