using DotnetApi.Models;
using DotnetApi.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CryptoController : ControllerBase
{
    private readonly CryptoService _cryptoService;

    public CryptoController(CryptoService cryptoService)
    {
        _cryptoService = cryptoService;
    }

    [HttpPost("encrypt")]
    public IActionResult Encrypt([FromBody] CryptoRequest request)
    {
        var result = _cryptoService.Encrypt(request.Message);
        return Ok(new
        {
            input = request.Message,
            output = result
        });
    }

    [HttpPost("decrypt")]
    public IActionResult Decrypt([FromBody] CryptoRequest request)
    {
        var result = _cryptoService.Decrypt(request.Message);
        return Ok(result);
    }
}