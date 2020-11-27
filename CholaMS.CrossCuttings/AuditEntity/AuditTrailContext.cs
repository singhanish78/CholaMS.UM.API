using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CholaMS.CrossCuttings.AuditEntity
{
    public partial class AuditTrailContext : DbContext
    {
        public AuditTrailContext()
        {
        }

        public AuditTrailContext(DbContextOptions<AuditTrailContext> options)
            : base(options)
        {
        }

        public virtual DbSet<TblNumberingScheme> TblNumberingScheme { get; set; }
        public virtual DbSet<TblServiceLogs> TblServiceLogs { get; set; }
        public virtual DbSet<TbllogException> TbllogException { get; set; }
        public virtual DbSet<TbllogJson> TbllogJson { get; set; }
        public virtual DbSet<VwUspGetNextQuoteNumber> VwUspGetNextQuoteNumber { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=104.211.226.119,3433;Database=CholaProviderPortalAuditTrail;User Id=ccuser;password=sqluser@123456;Trusted_Connection=False;MultipleActiveResultSets=true");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TblNumberingScheme>(entity =>
            {
                entity.HasKey(e => e.NumberingSchemeId)
                    .HasName("Pk_tblNumberingScheme");

                entity.ToTable("tblNumberingScheme");

                entity.Property(e => e.NumberingSchemeId)
                    .HasColumnType("numeric(18, 0)")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Fixedcode)
                    .HasColumnName("fixedcode")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Highestnumber).HasColumnName("highestnumber");

                entity.Property(e => e.Nextnumber).HasColumnName("nextnumber");

                entity.Property(e => e.NumberingType)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Rowguid)
                    .HasColumnName("rowguid")
                    .HasDefaultValueSql("(newsequentialid())");

                entity.Property(e => e.Step).HasColumnName("step");
            });

            modelBuilder.Entity<TblServiceLogs>(entity =>
            {
                entity.HasKey(e => e.LogId)
                    .HasName("pk_tblServiceLogs");

                entity.ToTable("tblServiceLogs");

                entity.Property(e => e.LogId)
                    .HasColumnType("numeric(18, 0)")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.InputOutput)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.LogXml).IsUnicode(false);

                entity.Property(e => e.ServiceName)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.TransactionId)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TbllogException>(entity =>
            {
                entity.HasKey(e => e.Logid)
                    .HasName("PK__tbllogEx__5E558250B7CAC5EC");

                entity.ToTable("tbllogException");

                entity.Property(e => e.Logid)
                    .HasColumnType("numeric(18, 0)")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Action)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Controller)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Createddate).HasColumnType("datetime");

                entity.Property(e => e.ErrorCode)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Exception).IsUnicode(false);

                entity.Property(e => e.UserName)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TbllogJson>(entity =>
            {
                entity.HasKey(e => e.Logid)
                    .HasName("PK__tbllogJs__5E55825062E40AFD");

                entity.ToTable("tbllogJson");

                entity.Property(e => e.Logid)
                    .HasColumnType("numeric(18, 0)")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Createddate).HasColumnType("datetime");

                entity.Property(e => e.Description)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Ipaddress)
                    .HasColumnName("IPAddress")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Json).IsUnicode(false);

                entity.Property(e => e.UserName)
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VwUspGetNextQuoteNumber>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VW_usp_GetNextQuoteNumber");

                entity.Property(e => e.Nextnumber).HasColumnName("nextnumber");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
