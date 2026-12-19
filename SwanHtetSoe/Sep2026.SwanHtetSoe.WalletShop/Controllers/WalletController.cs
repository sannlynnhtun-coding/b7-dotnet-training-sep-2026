using Microsoft.AspNetCore.Mvc;
using Sep2026.SwanHtetSoe.WalletShop.Models.RequestModels;
using Sep2026.WalletShop.Domain.Models.Wallet;
using Sep2026.WalletShop.Domain.Models.Sales;
using Sep2026.WalletShop.Features.SaleFeature;
using Sep2026.WalletShop.Features.WalletFeature;
using Sep2026.WalletShop.Domain.Consts;

namespace Sep2026.SwanHtetSoe.WalletShop.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletController : ControllerBase
{
    private readonly IWalletService _walletService;
    private readonly ISaleService   _saleService;

    public WalletController(IWalletService walletService, ISaleService saleService)
    {
        _walletService = walletService;
        _saleService   = saleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetWallets()
    {
        List<WalletDto> wallets = await _walletService.GetAllWallets();
        return Ok(wallets);
    }

    [HttpGet("Edit/{id}")]
    public async Task<IActionResult> GetWallet(int id)
    {
        WalletDto? wallet = await _walletService.FindWallet(id.ToString());
        if (wallet == null)
            return NotFound();

        return Ok(wallet);
    }

    [HttpPost]
    public async Task<IActionResult> CreateWallet([FromBody] WalletCreateRequestModel requestModel)
    {
        WalletCreateDto dto = new WalletCreateDto
        {
            Name          = requestModel.Name,
            Brand         = requestModel.Brand,
            Gender        = (GenderType)requestModel.Gender,
            Color         = requestModel.Color,
            Price         = requestModel.Price,
            StockQuantity = requestModel.StockQuantity
        };

        await _walletService.AddWallet(dto);
        return Ok("Saving Successful.");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpsertWallet(int id, [FromBody] WalletUpsertRequestModel requestModel)
    {
        WalletEditDto dto = new WalletEditDto
        {
            Id            = id,
            Name          = requestModel.Name,
            Brand         = requestModel.Brand,
            Gender        = (GenderType)requestModel.Gender,
            Color         = requestModel.Color,
            Price         = requestModel.Price,
            StockQuantity = requestModel.StockQuantity
        };

        try
        {
            await _walletService.EditWallet(dto);
            return Ok("Updating Successful.");
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteWallet(int id)
    {
        try
        {
            await _walletService.DeleteWallet(id);
            return Ok("Deleting Successful.");
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost("Sell")]
    public async Task<IActionResult> SellWallet([FromBody] SellWalletRequestModel requestModel)
    {
        SellResult<WalletDto> result = await _saleService.SellWalletAsync(new SellWalletDto
        {
            NameOrCode = requestModel.NameOrCode,
            Qty        = requestModel.Qty,
            UserId     = requestModel.UserId
        });

        IActionResult response = default!;

        result.Match(
            success:           ()  => response = Ok("Selling Successful."),
            walletNotFound:    ()  => response = NotFound("Wallet not found."),
            insufficientStock: ()  => response = BadRequest("Insufficient stock."),
            deductionFailed:   ()  => response = BadRequest("Stock deduction failed."));

        return response!;
    }
}
