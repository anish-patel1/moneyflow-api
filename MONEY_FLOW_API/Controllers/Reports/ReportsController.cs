using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MONEY_FLOW_API.IService;
using MONEY_FLOW_API.Model;
using System.Data.SqlClient;

namespace MONEY_FLOW_API.Controllers
{
    [Authorize]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;

        public ReportsController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        private async Task<IActionResult> ExecuteReportAsync<T>(Func<Task<T>> operation)
        {
            try
            {
                var data = await operation();
                return Ok(data);
            }
            catch (SqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    type = "error",
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    type = "error",
                    message = "Failed to load report data."
                });
            }
        }

        #region # Monthly Reconciliation Report
        [HttpPost]
        public Task<IActionResult> MonthlyReconciliation(Reports obj)
        {
            return ExecuteReportAsync(() => _reportsService.MonthlyReconciliation(obj));
        }

        [HttpPost]
        public Task<IActionResult> CategoryBreakdown(Reports obj)
        {
            return ExecuteReportAsync(() => _reportsService.CategoryBreakdown(obj));
        }
        #endregion

        #region # Year at a Glance (Expense Pivot)
        [HttpPost]
        public Task<IActionResult> YearAtAGlance(Reports obj)
        {
            return ExecuteReportAsync(() => _reportsService.YearAtAGlance(obj));
        }
        #endregion

        #region # Savings Summary & Trends
        [HttpPost]
        public Task<IActionResult> SavingsSummary(Reports obj)
        {
            return ExecuteReportAsync(() => _reportsService.SavingsSummary(obj));
        }
        #endregion
    }
}
