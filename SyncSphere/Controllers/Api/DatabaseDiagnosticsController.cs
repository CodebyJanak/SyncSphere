using System;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using SyncSphere.Data;

namespace SyncSphere.Controllers.Api
{
    [RoutePrefix("api/diagnostics")]
    public class DatabaseDiagnosticsController : ApiController
    {
#if DEBUG
        [HttpGet]
        [Route("database")]
        public async Task<IHttpActionResult> CheckDatabase()
        {
            using (var context = new ApplicationDbContext())
            {
                try
                {
                    var databaseName = await context.Database
                        .SqlQuery<string>("SELECT DB_NAME()")
                        .SingleAsync();

                    if (!string.Equals(databaseName, "SyncSphereDB", StringComparison.OrdinalIgnoreCase))
                    {
                        Trace.TraceError("Database connectivity check reached an unexpected database: {0}.", databaseName);
                        return Content(HttpStatusCode.ServiceUnavailable, new { connected = false, message = "The configured database is not SyncSphereDB." });
                    }

                    return Ok(new { connected = true, database = databaseName });
                }
                catch (SqlException exception)
                {
                    Trace.TraceError("Database connectivity check failed: {0}", exception);
                    return Content(HttpStatusCode.ServiceUnavailable, new { connected = false, message = "The database is unavailable." });
                }
            }
        }
#endif
    }
}
