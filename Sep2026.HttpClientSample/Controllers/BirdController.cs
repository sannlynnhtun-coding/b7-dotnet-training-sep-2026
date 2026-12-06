using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Sep2026.HttpClientSample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BirdController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public BirdController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> GetBirdsAsync()
    {
        HttpClient client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(_configuration.GetSection("ThirdPartyApiUrl").Value!);
        var response = await client.GetAsync("/birds");

        if (!response.IsSuccessStatusCode)
        {
            return StatusCode((int)response.StatusCode);
            //return StatusCode(401, new { });
        }

        string json = await response.Content.ReadAsStringAsync();

        List<ThirdPartyBirdResponse> thirdPartyBirds = JsonConvert.DeserializeObject<List<ThirdPartyBirdResponse>>(json)!;

        List<BirdResponse> birds = thirdPartyBirds.Select(x => new BirdResponse
        {
            BirdId = x.Id,
            BirdName = x.BirdMyanmarName,
            BirdDescription = x.Description
        }).ToList();

        return Ok(birds);
    }
}

public class BirdResponse
{
    public int BirdId { get; set; }
    public string BirdName { get; set; }
    public string BirdDescription { get; set; }
}

public class ThirdPartyBirdResponse
{
    public int Id { get; set; }
    public string BirdMyanmarName { get; set; }
    public string BirdEnglishName { get; set; }
    public string Description { get; set; }
    public string ImagePath { get; set; }
}

