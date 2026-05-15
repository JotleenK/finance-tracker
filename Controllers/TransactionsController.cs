
using financeTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace financeTracker.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class TransactionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionsController(AppDbContext context)
        {
            _context = context;
        }

        //GET: api/transactions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaction>>> GetTransactions()
        {
            return await _context.Transactions
                .Include(t => t.Category)
                .OrderByDescending(t => t.Date)
                .ToListAsync();
        }

        //GET: api/transactions/summary
        [HttpGet("summary")]
        public async Task<ActionResult> GetSummary()
        {

            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .ToListAsync();
            
            var totalIncome = transactions
                .Where(t => t.Category?.Type == "Income")
                .Sum(t => t.Amount);

            var totalExpenses = transactions
                .Where(t => t.Category?.Type == "Expense")
                .Sum(t => t.Amount);

            return Ok(new
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpenses,
                Balance = totalIncome - totalExpenses
            });
        }

        //POST: api/transactions
        [HttpPost]
        public async Task<ActionResult<Transaction>> CreateTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTransactions), new { id = transaction.Id }, transaction);
        } 

        //DELETE: api/transactions/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
            {
                return NotFound();
            }

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
 
}