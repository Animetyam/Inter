using MongoDB.Bson;
using MongoDB.Driver;
using Serilog;

namespace Inter
{
    public class Mongo
    {
        public static MongoClient Client = new MongoClient("mongodb://localhost:27017");

        public static async Task<List<string>> AddNewAgencies(List<FundingAgency> fundingAgencies)
        {
            List<string> res = new List<string>();
            var db = Client.GetDatabase("Agency_Contracts");
            var agencyDb = db.GetCollection<FundingAgency>("Funding_Agencies");
            List<FundingAgency> newAgencies = new List<FundingAgency>();
            ApiConfig conf = Program.CurrentSearchConf;
            foreach (var item in fundingAgencies)
            {
                var filter = new BsonDocument { { "AgencyId", item.AgencyId } };
                List<FundingAgency> agencies = await agencyDb.Find(filter).ToListAsync();
                if (agencies.Count == 0)
                {
                    newAgencies.Add(item);
                    res.Add(item.SubTierAgency[1]);
                }
                else
                {
                    if (!conf.SearchingAgencies.ContainsKey(item.SubTierAgency[1]))
                    {
                        conf.SearchingAgencies.Add(item.SubTierAgency[1], item.BdId);
                    }
                }
            }
            if (newAgencies.Count > 0)
            {
                await agencyDb.InsertManyAsync(newAgencies);
                foreach (var item in newAgencies)
                {
                    var filter = new BsonDocument { { "AgencyId", item.AgencyId } };
                    List<FundingAgency> agencies = await agencyDb.Find(filter).ToListAsync();
                    conf.SearchingAgencies.Add(item.SubTierAgency[1], agencies[0].BdId);
                }
            }
            await ChangeCurrentApiConfig(conf);
            return res;
        }

        public static async Task ChangeCurrentConfig(Config newConf)
        {
            var db = Client.GetDatabase("Agency_Contracts");
            db.DropCollection("App_Config");
            var config = db.GetCollection<Config>("App_Config");
            await config.InsertOneAsync(newConf);
        }

        public static async Task ChangeCurrentApiConfig(ApiConfig newConf)
        {
            var db = Client.GetDatabase("Agency_Contracts");
            db.DropCollection("Search_Api_Config");
            var configApiDb = db.GetCollection<ApiConfig>("Search_Api_Config");
            Program.CurrentSearchConf = newConf;
            await configApiDb.InsertOneAsync(newConf);
        }

        public static async Task CreateDefault()
        {
            var db = Client.GetDatabase("Agency_Contracts");
            var configDb = db.GetCollection<Config>("App_Config");
            Config defaultConf = new Config();
            await configDb.InsertOneAsync(defaultConf);
            var agencyDb = db.GetCollection<FundingAgency>("Funding_Agencies");
            FundingAgency defultAgency = new FundingAgency();
            await agencyDb.InsertOneAsync(defultAgency);
            var filter = new BsonDocument { { "AgencyId", defultAgency.AgencyId } };
            List<FundingAgency> agencies = await agencyDb.Find(filter).ToListAsync();
            var configApiDb = db.GetCollection<ApiConfig>("Search_Api_Config");
            ApiConfig searchingAgencys = new ApiConfig();
            searchingAgencys.SearchingAgencies.Add("Defense Advanced Research Projects Agency", agencies[0].BdId);
            await configApiDb.InsertOneAsync(searchingAgencys);
            Program.CurrentSearchConf = searchingAgencys;
            List<Awards> contracts = await UsaSpendingApi.CheckUsaSpending(defultAgency.SubTierAgency[1]);
            await CheckDataBase(contracts);
        }

        public static async Task CheckConfig()
        {
            var db = Client.GetDatabase("Agency_Contracts");
            var colNames = await db.ListCollectionNamesAsync();
            List<string> names = colNames.ToList();
            if (!names.Contains("Search_Api_Config") || !names.Contains("App_Config")) 
            {
                await CreateDefault();
            }
        }

        public static async Task GetCurrentConfig()
        {
            var db = Client.GetDatabase("Agency_Contracts");
            var config = db.GetCollection<Config>("App_Config");
            List<Config> currentConf = await config.Find(new BsonDocument()).ToListAsync();
            Program.CurrentConfig = currentConf[0];
            currentConf[0].LastLaunch = DateTime.Now;
            var filter = new BsonDocument { { "BdId", Program.CurrentConfig.BdId } };
            await config.ReplaceOneAsync(filter, currentConf[0]);
            var searchConf = db.GetCollection<ApiConfig>("Search_Api_Config");
            List<ApiConfig> apiConfigs = await searchConf.Find(new BsonDocument()).ToListAsync();
            Program.CurrentSearchConf = apiConfigs[0];
        }

        public static async Task CreateDb(List<Awards> contracts)
        {
            var db = Client.GetDatabase("Agency_Contracts");
            var awards = db.GetCollection<Awards>("Contracts");
            await awards.InsertManyAsync(contracts);
        }

        public static async Task<List<Awards>> CheckDataBase(List<Awards> award_Id)
        {
            var db = Client.GetDatabase("Agency_Contracts");
            var awards = db.GetCollection<Awards>("Contracts");
            List<Awards> newAW = new List<Awards>();
            foreach (var item in award_Id)
            {
                var filter = new BsonDocument { { "AwardsId", item.AwardsId } };
                List<Awards> users = await awards.Find(filter).ToListAsync();
                if (users.Count == 0)
                {
                    newAW.Add(item);
                }
            }
            if (newAW.Count > 0)
            {
                await awards.InsertManyAsync(newAW);
            }
            return newAW;
        }
    }
}

