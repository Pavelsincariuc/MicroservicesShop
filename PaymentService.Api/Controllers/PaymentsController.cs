using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Api.Data;
using PaymentService.Api.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PaymentService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentsDbContext _context;
        private readonly ILogger<PaymentsController> _logger;

        public PaymentsController(PaymentsDbContext context, ILogger<PaymentsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // POST api/payments/process  ---- ОПЛАТА
        [HttpPost("process")]
        public async Task<ActionResult<PaymentResultDto>> Process(PaymentRequestDto request)
        {
            var payment = new Payment
            {
                UserId = request.UserId,
                Amount = request.Amount,
                Status = "Success",
                ExternalTransactionId = Guid.NewGuid().ToString()
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Payment processed for {UserId} amount {Amount}",
                request.UserId, request.Amount);

            var result = new PaymentResultDto
            {
                Success = true,
                TransactionId = payment.ExternalTransactionId,
                ErrorMessage = null
            };

            return Ok(result);
        }

        // GET api/payments  ---- ВСЕ ОПЛАТЫ
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Payment>>> GetAll()
        {
            var payments = await _context.Payments
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(payments);
        }

        // GET api/payments/byUser/{userId}  ---- ОПЛАТЫ КОНКРЕТНОГО ПОЛЬЗОВАТЕЛЯ
        [HttpGet("byUser/{userId}")]
        public async Task<ActionResult<IEnumerable<Payment>>> GetByUser(string userId)
        {
            var payments = await _context.Payments
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(payments);
        }
    }
}
