using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Inter
{
    public class Awards
    {
        [BsonId]
        public ObjectId BdId { get; set; }

        public string? LinkOnAward { get; set; }

        public string? AwardsId { get; set; }

        public string? RecipientName { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartDate { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndDate { get; set; }

        public double AwardAmount { get; set; }

        public string? AwardingAgency { get; set; }

        public string? AwardingSubAgency { get; set; }

        public string? ContractAwardType { get; set; }

        public string? FundingAgency { get; set; }

        public string? FundingSubAgency { get; set; }

        public string? Description { get; set; }

        public ObjectId LinkOnFundingAgency { get; set; }
    }
}