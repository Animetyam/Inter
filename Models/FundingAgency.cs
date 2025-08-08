using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Inter
{
    public class FundingAgency
    {
        [BsonId]
        public ObjectId BdId { get; set; }

        public int AgencyId { get; set; } = 1216;

        public bool TopTierFlag { get; set; } = false;

        public List<string> TopTierAgency { get; set; } = new List<string>
        {
            "toptier code - 097",
            "abbreviation - DOD",
            "Department of Defense"
        };
        public List<string> SubTierAgency { get; set; } = new List<string>
        {
            "abbreviation - DARPA",
            "Defense Advanced Research Projects Agency"
        };
    }
}

