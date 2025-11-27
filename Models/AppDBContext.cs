using Microsoft.EntityFrameworkCore;

namespace ElectronicSignature.Models
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        public DbSet<user> Users { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Signature> Signatures { get; set; }
        public DbSet<AuditTrial> AuditTrials { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<SignaturePlacement> SignaturePlacements { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>()
                .HasMany(d => d.Signatures)
                .WithOne(s => s.Document);

            modelBuilder.Entity<Document>()
                .HasMany(d => d.AuditTrials)
                .WithOne(a => a.Document);

            modelBuilder.Entity<user>()
                .HasMany(u => u.UploadedDocuments)
                .WithOne(d => d.Uploader);

            modelBuilder.Entity<user>()
                .HasOne(u => u.Department)
                .WithMany(d => d.Users)
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.DepartmentAdmin)
                .WithMany()
                .HasForeignKey(d => d.DepartmentAdminId)
                .OnDelete(DeleteBehavior.Restrict);
          
            modelBuilder.Entity<Signature>()
                .HasIndex(s => s.UserId)
                .IsUnique();
        
    }
    
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=SHIMAA_HAFEZ\\SQLEXPRESS;Initial Catalog=Signature;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Database=Signature;Trusted_Connection=true;");
            }
        }
    }
}
