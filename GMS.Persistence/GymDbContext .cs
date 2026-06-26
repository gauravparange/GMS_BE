using Microsoft.EntityFrameworkCore;
using GMS.Domain;


namespace GMS.Persistence
{
    public class GymDbContext : DbContext
    {
        public GymDbContext(DbContextOptions<GymDbContext> option) : base(option)
        {
            
        }
        public DbSet<Members> Members => Set<Members>();
        public DbSet<MemberSubscription> MemberSubscriptions => Set<MemberSubscription>();
        public DbSet<Payment> Payment => Set<Payment>();
        public DbSet<Roles> Roles => Set<Roles>();
        public DbSet<SubscriptionPlans> SubscriptionPlans => Set<SubscriptionPlans>();
        public DbSet<Users> Users => Set<Users>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
