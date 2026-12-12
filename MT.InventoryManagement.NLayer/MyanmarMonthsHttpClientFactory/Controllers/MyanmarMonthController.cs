using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json.Serialization;

namespace MyanmarMonthsHttpClientFactory.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MyanmarMonthController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;


    public MyanmarMonthController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }
    [HttpGet]
    public async Task<IActionResult> GetMyanmarMonths()
    {
        HttpClient client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
        var response = await client.GetAsync("/myanmar-months");

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
        }

        var json = await response.Content.ReadAsStringAsync();
        List<ThirdPartyResponse> thirdPartyMonths = JsonConvert.DeserializeObject<List<ThirdPartyResponse>>(json)!;
        List<MyanmarMonthResponse> myanmarMonths = thirdPartyMonths.Select(x => new MyanmarMonthResponse {
            Id = x.Id,
            MonthMm = x.MonthMm,
            FestivalMm = x.FestivalMm
        }).ToList();

        return Ok(myanmarMonths);
    }
}



public class ThirdPartyResponse
    {
        public int Id { get; set; }
        public string MonthMm { get; set; }
        public string MonthEn { get; set; }
        public string FestivalMm { get; set; }
        public string FestivalEn { get; set; }
        public string Description { get; set; }
        public string Detail { get; set; }
    }

    public class MyanmarMonthResponse
    {
        public int Id { get; set; }
        public string MonthMm { get; set; }
        public string FestivalMm { get; set; }
    }

