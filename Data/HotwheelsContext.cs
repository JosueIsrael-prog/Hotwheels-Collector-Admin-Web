using Microsoft.EntityFrameworkCore;

namespace HotwheelsCollector.Admin.Data
{
    public class HotwheelsContext : DbContext
    {
        public HotwheelsContext(DbContextOptions<HotwheelsContext> options)
            : base(options)
        {
        }

        // Add DbSets here as models are created
    }
}
