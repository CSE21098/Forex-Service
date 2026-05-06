using System.Security.Claims;
using ForexService.DTOs.Transaction;
using ForexService.Helpers;
using ForexService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ForexService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionController(ITransactionService transactionService) : ControllerBase
    {
        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // POST api/transaction/preview
        [HttpPost("preview")]
        public async Task<ActionResult<FeePreviewResponseDto>> Preview([FromBody] FeePreviewDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            return Ok(await transactionService.PreviewFeeAsync(dto));
        }

        // POST api/transaction/send
        [HttpPost("send")]
        public async Task<ActionResult<TransactionResponseDto>> Send([FromBody] SendMoneyDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await transactionService.SendMoneyAsync(dto, UserId);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        // GET api/transaction
        [HttpGet]
        public async Task<ActionResult<PagedResult<TransactionResponseDto>>> GetHistory(
            [FromQuery] TransactionFilterDto filter) =>
            Ok(await transactionService.GetHistoryAsync(UserId, filter));

        // GET api/transaction/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TransactionResponseDto>> GetById(int id) =>
            Ok(await transactionService.GetByIdAsync(id, UserId));

        // GET api/transaction/{id}/pdf
        [HttpGet("{id:int}/pdf")]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var pdf = await transactionService.GeneratePdfReceiptAsync(id, UserId);
            return File(pdf, "application/pdf", $"receipt-{id}.pdf");
        }
    }
}
