using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CIS341_lab4.Pages
{
    public class StatusCodeModel : PageModel
    {
        private readonly ILogger<StatusCodeModel> _logger;
        public StatusCodeModel(ILogger<StatusCodeModel> logger)
        {
            _logger = logger;
        }

        public int OriginalStatusCode { get; set; }

            public string? OriginalPathAndQuery { get; set; }

            public void OnGet(int statusCode)
            {
                OriginalStatusCode = statusCode;

                var statusCodeReExecuteFeature =
                    HttpContext.Features.Get<IStatusCodeReExecuteFeature>();

                if (statusCodeReExecuteFeature is not null)
                {
                    OriginalPathAndQuery = string.Join(
                        statusCodeReExecuteFeature.OriginalPathBase,
                        statusCodeReExecuteFeature.OriginalPath,
                        statusCodeReExecuteFeature.OriginalQueryString);
                }
                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
            _logger.LogInformation($"HTTP StatuCode: {statusCode}, Requested URL: {OriginalPathAndQuery}, User Agent: {userAgent}");
            }

        }
    }

