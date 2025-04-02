using Newtonsoft.Json;
using TrazoApi.Application.Models;
using TrazoApi.Data.Seeds.Interfaces;

namespace TrazoApi.Data.Seeds.Fake
{
    public class SeedFake(
        DataContext context,
        IConfiguration config
        ) : ISeed
    {
        private readonly DataContext _context = context;
        private readonly IConfiguration _config = config;
        private readonly string pathData = "Data/SeedData/Fake";
        public void SeedAll()
        {
            var seedData = _config.GetSection("DataParams:SeedData").Value;
            if (seedData == "True")
            {
                //SeedFakeData();
            }
        }

  


    }
}