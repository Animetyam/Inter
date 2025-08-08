using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using Newtonsoft.Json;

namespace Inter
{
    public static class UsaSpendingApi
    {
        public static HttpClient sharedClient = new()
        {
            BaseAddress = new Uri(Program.CurrentSearchConf.LinkForApiSearch),
        };

        public static async Task<List<FundingAgency>> FindAgency(string searching_text)
        {
            List<FundingAgency> foundedAgencies = new List<FundingAgency>();
            try
            {
                var body = new
                {
                    search_text = searching_text,
                    limit = 20
                };

                string json = Newtonsoft.Json.JsonConvert.SerializeObject(body);

                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{Program.CurrentSearchConf.LinkForApiSearch}/api/v2/autocomplete/funding_agency/"),
                    Content = new StringContent(json, Encoding.UTF8, MediaTypeNames.Application.Json),
                };
                var response = await sharedClient.SendAsync(request).ConfigureAwait(false);
                response.EnsureSuccessStatusCode()
                    .WriteRequestToConsole();
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var data = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
                if (data != null)
                {
                    for (int i = 0; i < data.results.Count; i++)
                    {
                        string topAbbr = data.results[i]["toptier_agency"]["abbreviation"];
                        string subAbbr = data.results[i]["subtier_agency"]["abbreviation"];
                        if (topAbbr == null) 
                        {
                            topAbbr = "None";
                        }
                        if (subAbbr == null) 
                        {
                            subAbbr = "None";
                        }
                        foundedAgencies.Add(new FundingAgency
                        {
                            AgencyId = data.results[i]["id"],
                            TopTierFlag = data.results[i]["toptier_flag"],
                            TopTierAgency = new List<string> {
                                $"toptier code - {data.results[i]["toptier_agency"]["toptier_code"].ToString()}",
                                $"abbreviation - {topAbbr}",
                                {data.results[i]["toptier_agency"]["name"].ToString()}
                            },
                            SubTierAgency = new List<string> {
                                $"abbreviation - {subAbbr}",
                                {data.results[i]["subtier_agency"]["name"].ToString()}
                            }
                        });
                    }
                }
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return foundedAgencies;
        }


        public static async Task<List<Awards>> CheckUsaSpending(string searchingAgency)
        {
            var filters = new
            {
                subawards = false,
                limit = 10,
                sort = "Start Date",
                filters = new
                {
                    award_type_codes = new[] { "A", "B", "C", "D" },
                    agencies = new[]
                    {
                        new {
                                type = "funding",
                                tier = "subtier",
                                name = searchingAgency
                            }
                    },
                },
                fields = new[]
                {
                    "Award ID",
                    "Recipient Name",
                    "Start Date",
                    "End Date",
                    "Award Amount",
                    "Awarding Agency",
                    "Awarding Sub Agency",
                    "Contract Award Type",
                    "Funding Agency",
                    "Funding Sub Agency",
                    "Description",
                    "generated_internal_id"
                }
            };
            using StringContent jsonContent = new(
                System.Text.Json.JsonSerializer.Serialize(filters),
                Encoding.UTF8,
                "application/json");
            using HttpResponseMessage response = await sharedClient.PostAsync(
                "api/v2/search/spending_by_award",
                jsonContent);
            response.EnsureSuccessStatusCode()
                .WriteRequestToConsole();
            var jsonResponse = await response.Content.ReadAsStringAsync();
            List<Awards> awards = new List<Awards>();
            var data = JsonConvert.DeserializeObject<dynamic>(jsonResponse);
            if (data != null)
            {
                for (int i = 0; i < data.results.Count; i++)
                {
                    string[] end = data.results[i]["End Date"].ToString().Split('-');
                    string[] start = data.results[i]["Start Date"].ToString().Split('-');
                    awards.Add(new Awards
                    {
                        AwardsId = data.results[i]["Award ID"],
                        RecipientName = data.results[i]["Recipient Name"],
                        StartDate = new DateTime(Convert.ToInt32(start[0]), Convert.ToInt32(start[1]), Convert.ToInt32(start[2])),
                        EndDate = new DateTime(Convert.ToInt32(end[0]), Convert.ToInt32(end[1]), Convert.ToInt32(end[2])),
                        AwardAmount = Convert.ToDouble(data.results[i]["Award Amount"]),
                        AwardingAgency = data.results[i]["Awarding Agency"],
                        AwardingSubAgency = data.results[i]["Awarding Sub Agency"],
                        ContractAwardType = data.results[i]["Contract Award Type"],
                        FundingAgency = data.results[i]["Funding Agency"],
                        FundingSubAgency = data.results[i]["Funding Sub Agency"],
                        Description = data.results[i]["Description"],
                        LinkOnAward = data.results[i]["generated_internal_id"],
                        LinkOnFundingAgency = Program.CurrentSearchConf.SearchingAgencies[searchingAgency]
                    });
                }
            }
            return awards;
        }

    }

    static class HttpResponseMessageExtensions
    {
        internal static void WriteRequestToConsole(this HttpResponseMessage response)
        {
            if (response is null)
            {
                return;
            }

            var request = response.RequestMessage;
            Console.Write($"{request?.Method} ");
            Console.Write($"{request?.RequestUri} ");
            Console.WriteLine($"HTTP/{request?.Version}");
        }
    }

}


