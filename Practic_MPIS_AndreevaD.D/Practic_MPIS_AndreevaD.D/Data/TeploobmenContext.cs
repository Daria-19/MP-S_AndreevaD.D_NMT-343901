using Microsoft.EntityFrameworkCore;

namespace Practic_MPIS_AndreevaD.D_.Data
{
    public class TeploobmenContext :DbContext
    {
        public DbSet<InputData> InputDatas { get; set; }

        public DbSet<User> Users { get; set; }

        public TeploobmenContext(DbContextOptions<TeploobmenContext> options) : base(options)
        { 

        }
    }
}
