using Microsoft.EntityFrameworkCore;


namespace GymManagement
{
    public class GMSContext : DbContext
    {
        public GMSContext(DbContextOptions<GMSContext> option) : base(option)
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
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GMSContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
