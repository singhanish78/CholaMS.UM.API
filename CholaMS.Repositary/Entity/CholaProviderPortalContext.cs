using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CholaMS.Repositary.Entity
{
    public partial class CholaProviderPortalContext : DbContext
    {
        public CholaProviderPortalContext()
        {
        }

        public CholaProviderPortalContext(DbContextOptions<CholaProviderPortalContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AspNetRoleClaims> AspNetRoleClaims { get; set; }
        public virtual DbSet<AspNetRoles> AspNetRoles { get; set; }
        public virtual DbSet<AspNetUserClaims> AspNetUserClaims { get; set; }
        public virtual DbSet<AspNetUserLogins> AspNetUserLogins { get; set; }
        public virtual DbSet<AspNetUserRoles> AspNetUserRoles { get; set; }
        public virtual DbSet<AspNetUserTokens> AspNetUserTokens { get; set; }
        public virtual DbSet<AspNetUsers> AspNetUsers { get; set; }
        public virtual DbSet<TblBilling> TblBilling { get; set; }
        public virtual DbSet<TblClaimAudittrail> TblClaimAudittrail { get; set; }
        public virtual DbSet<TblClaimServiceResponce> TblClaimServiceResponce { get; set; }
        public virtual DbSet<TblClaimStatus> TblClaimStatus { get; set; }
        public virtual DbSet<TblCpt> TblCpt { get; set; }
        public virtual DbSet<TblDiagnosis> TblDiagnosis { get; set; }
        public virtual DbSet<TblDoctorDetails> TblDoctorDetails { get; set; }
        public virtual DbSet<TblDocuments> TblDocuments { get; set; }
        public virtual DbSet<TblHospitalDetails> TblHospitalDetails { get; set; }
        public virtual DbSet<TblHospitalPaymentDetails> TblHospitalPaymentDetails { get; set; }
        public virtual DbSet<TblHospitalQuery> TblHospitalQuery { get; set; }
        public virtual DbSet<TblIcd> TblIcd { get; set; }
        public virtual DbSet<TblMasPermission> TblMasPermission { get; set; }
        public virtual DbSet<TblNumberingScheme> TblNumberingScheme { get; set; }
        public virtual DbSet<TblPcs> TblPcs { get; set; }
        public virtual DbSet<TblmstClaimstatus> TblmstClaimstatus { get; set; }
        public virtual DbSet<TblmstCpt> TblmstCpt { get; set; }
        public virtual DbSet<TblmstDiagnosis> TblmstDiagnosis { get; set; }
        public virtual DbSet<TblmstDoctorQualification> TblmstDoctorQualification { get; set; }
        public virtual DbSet<TblmstIcd> TblmstIcd { get; set; }
        public virtual DbSet<TblmstPcs> TblmstPcs { get; set; }
        public virtual DbSet<TblmstPed> TblmstPed { get; set; }
        public virtual DbSet<TblmstRoomType> TblmstRoomType { get; set; }
        public virtual DbSet<TblmstScreenValidator> TblmstScreenValidator { get; set; }
        public virtual DbSet<TblmstStateRegCouncil> TblmstStateRegCouncil { get; set; }
        public virtual DbSet<TblmstTreatmentType> TblmstTreatmentType { get; set; }
        public virtual DbSet<Tblmstdocuments> Tblmstdocuments { get; set; }
        public virtual DbSet<Tblmstotcproducts> Tblmstotcproducts { get; set; }
        public virtual DbSet<VmGetDashBoardCount> VmGetDashBoardCount { get; set; }
        public virtual DbSet<VmGetDashBoardDetails> VmGetDashBoardDetails { get; set; }
        public virtual DbSet<VmUspClaimSearch> VmUspClaimSearch { get; set; }
        public virtual DbSet<VmUspPaymentSearch> VmUspPaymentSearch { get; set; }
        public virtual DbSet<VmUspPaymentSearchPendingDownload> VmUspPaymentSearchPendingDownload { get; set; }
        public virtual DbSet<VmUspPaymentSearchReconciliationDownload> VmUspPaymentSearchReconciliationDownload { get; set; }
        public virtual DbSet<VmUspPaymentSearchpaidDownload> VmUspPaymentSearchpaidDownload { get; set; }
        public virtual DbSet<VwUspGetNextQuoteNumber> VwUspGetNextQuoteNumber { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=52.140.40.53,3433;Database=CholaProviderPortalDB;User Id=ccuser;password=sqluser@123456;Trusted_Connection=False;MultipleActiveResultSets=true");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AspNetRoleClaims>(entity =>
            {
                entity.Property(e => e.RoleId)
                    .IsRequired()
                    .HasMaxLength(450);

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetRoleClaims)
                    .HasForeignKey(d => d.RoleId);
            });

            modelBuilder.Entity<AspNetRoles>(entity =>
            {
                entity.Property(e => e.Name).HasMaxLength(256);

                entity.Property(e => e.NormalizedName).HasMaxLength(256);
            });

            modelBuilder.Entity<AspNetUserClaims>(entity =>
            {
                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(450);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserClaims)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserLogins>(entity =>
            {
                entity.HasKey(e => new { e.LoginProvider, e.ProviderKey });

                entity.Property(e => e.LoginProvider).HasMaxLength(128);

                entity.Property(e => e.ProviderKey).HasMaxLength(128);

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(450);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserLogins)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserRoles>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.RoleId });

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.RoleId);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserRoles)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUserTokens>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.LoginProvider, e.Name });

                entity.Property(e => e.LoginProvider).HasMaxLength(128);

                entity.Property(e => e.Name).HasMaxLength(128);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AspNetUserTokens)
                    .HasForeignKey(d => d.UserId);
            });

            modelBuilder.Entity<AspNetUsers>(entity =>
            {
                entity.Property(e => e.Discriminator).IsRequired();

                entity.Property(e => e.Email).HasMaxLength(256);

                entity.Property(e => e.NormalizedEmail).HasMaxLength(256);

                entity.Property(e => e.NormalizedUserName).HasMaxLength(256);

                entity.Property(e => e.ProviderName).HasMaxLength(150);

                entity.Property(e => e.Status).HasMaxLength(150);

                entity.Property(e => e.UserName).HasMaxLength(256);
            });

            modelBuilder.Entity<TblBilling>(entity =>
            {
                entity.HasKey(e => e.BillingId)
                    .HasName("Pk_tblBilling_BillingID");

                entity.ToTable("tblBilling");

                entity.Property(e => e.BillingId).HasColumnName("BillingID");

                entity.Property(e => e.AmbulanceCharges).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.Icucharges)
                    .HasColumnName("ICUCharges")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.InvestigationCharges).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.MedicineConsumableCharges).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.MiscellaneousCharges).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Otcharges)
                    .HasColumnName("OTCharges")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Others).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.PackageCharges).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ProfessionalFeeCharges).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.RoomNursingCharges).HasColumnType("decimal(18, 2)");

                entity.Property(e => e.TotalCharges).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblBilling)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblBilling_HospitalDetailsID");
            });

            modelBuilder.Entity<TblClaimAudittrail>(entity =>
            {
                entity.HasKey(e => e.AuditId)
                    .HasName("Pk_tblClaimAudittrail_AuditID");

                entity.ToTable("tblClaimAudittrail");

                entity.Property(e => e.AuditId).HasColumnName("AuditID");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Createddate).HasColumnType("datetime");

                entity.Property(e => e.DashBoardId).HasColumnName("DashBoardID");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblClaimAudittrail)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblClaimAudittrail_HospitalDetailsID");
            });

            modelBuilder.Entity<TblClaimServiceResponce>(entity =>
            {
                entity.ToTable("tblClaimServiceResponce");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Amount).HasColumnType("numeric(18, 2)");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Createddate).HasColumnType("datetime");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.OldStatus)
                    .HasColumnName("oldStatus")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Remarks)
                    .HasColumnName("remarks")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblClaimServiceResponce)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblClaimServiceResponce_HospitalDetailsID");
            });

            modelBuilder.Entity<TblClaimStatus>(entity =>
            {
                entity.HasKey(e => e.ClaimId)
                    .HasName("Pk_tblClaimDetails_ClaimID");

                entity.ToTable("tblClaimStatus");

                entity.Property(e => e.ClaimId).HasColumnName("ClaimID");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Createddate).HasColumnType("datetime");

                entity.Property(e => e.DashBoardId).HasColumnName("DashBoardID");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.ProviderId)
                    .HasColumnName("ProviderID")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Reason)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.Updateddate).HasColumnType("datetime");

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblClaimStatus)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblClaimStatus_HospitalDetailsID");
            });

            modelBuilder.Entity<TblCpt>(entity =>
            {
                entity.HasKey(e => e.Cptid)
                    .HasName("Pk_tblCPT_CPTID");

                entity.ToTable("tblCPT");

                entity.Property(e => e.Cptid).HasColumnName("CPTID");

                entity.Property(e => e.Cpt)
                    .HasColumnName("CPT")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DiagnosisId).HasColumnName("DiagnosisID");

                entity.Property(e => e.Value)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.HasOne(d => d.Diagnosis)
                    .WithMany(p => p.TblCpt)
                    .HasForeignKey(d => d.DiagnosisId)
                    .HasConstraintName("Fk_tblCPT_DiagnosisID");
            });

            modelBuilder.Entity<TblDiagnosis>(entity =>
            {
                entity.HasKey(e => e.DiagnosisId)
                    .HasName("Pk_tblDiagnosis_DiagnosisID");

                entity.ToTable("tblDiagnosis");

                entity.Property(e => e.DiagnosisId).HasColumnName("DiagnosisID");

                entity.Property(e => e.ClinicalSymptoms)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Diagnosis)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DurationofIllness)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Etiology)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Gpla)
                    .HasColumnName("GPLA")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.InitialDiagnosis)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Isvalid).HasColumnName("isvalid");

                entity.Property(e => e.LineOfTreatment)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.MedicalConditionsKnown)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.NormalLscs)
                    .HasColumnName("Normal_LSCS")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Others)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PackageAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.PackageName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Ped)
                    .HasColumnName("PED")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Remarks)
                    .HasMaxLength(2500)
                    .IsUnicode(false);

                entity.Property(e => e.TreatmentType)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblDiagnosis)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblHospitalDetails_tblDiagnosis_HospitalDetailsID");
            });

            modelBuilder.Entity<TblDoctorDetails>(entity =>
            {
                entity.HasKey(e => e.DoctorDetailsId)
                    .HasName("Pk_tblDoctorDetails_DoctorDetailsID");

                entity.ToTable("tblDoctorDetails");

                entity.Property(e => e.DoctorDetailsId).HasColumnName("DoctorDetailsID");

                entity.Property(e => e.DiagnosisId).HasColumnName("DiagnosisID");

                entity.Property(e => e.Qualification)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.RegistrationNumber)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.StateRegistrationCouncil)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.TreatingDoctorName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Diagnosis)
                    .WithMany(p => p.TblDoctorDetails)
                    .HasForeignKey(d => d.DiagnosisId)
                    .HasConstraintName("Fk_tblDoctorDetails_DiagnosisID");
            });

            modelBuilder.Entity<TblDocuments>(entity =>
            {
                entity.HasKey(e => e.DocumentsId)
                    .HasName("Pk_tblDocuments_DocumentsID");

                entity.ToTable("tblDocuments");

                entity.Property(e => e.DocumentsId).HasColumnName("DocumentsID");

                entity.Property(e => e.Document)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DocumentMasterId).HasColumnName("DocumentMasterID");

                entity.Property(e => e.DocumentPath)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Filename)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblDocuments)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblDocuments_HospitalDetailsID");
            });

            modelBuilder.Entity<TblHospitalDetails>(entity =>
            {
                entity.HasKey(e => e.HospitalDetailsId)
                    .HasName("HospitalDetailsID");

                entity.ToTable("tblHospitalDetails");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.AdmissionType)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.AlcoholConsumption)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CertificateEndDate).HasColumnType("datetime");

                entity.Property(e => e.CertificateNumber)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.Property(e => e.CertificateStartDate).HasColumnType("datetime");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CorporateName)
                    .HasColumnName("corporateName")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DateOfbirth)
                    .HasColumnName("DateOFBirth")
                    .HasColumnType("datetime");

                entity.Property(e => e.DeathCase)
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Doa)
                    .HasColumnName("DOA")
                    .HasColumnType("datetime");

                entity.Property(e => e.Dod)
                    .HasColumnName("DOD")
                    .HasColumnType("datetime");

                entity.Property(e => e.EmergencyContactName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.EmergencyContactNumber).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.EmergencyEmail)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.FirstReportedDate).HasColumnType("datetime");

                entity.Property(e => e.Ipdnumber)
                    .HasColumnName("IPDNumber")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.LossDateTime).HasColumnType("datetime");

                entity.Property(e => e.LossType)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.MemberAttachmentDate).HasColumnType("datetime");

                entity.Property(e => e.MemberId)
                    .HasColumnName("MemberID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.MlcFirnumber)
                    .HasColumnName("MLC_FIRNumber")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Mlcradio)
                    .HasColumnName("MLCRadio")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.NotifyDate).HasColumnType("datetime");

                entity.Property(e => e.OldClaimNumber)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.PatientAge)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PatientGender)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PatientName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PatientRelationship)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyNumber)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ProviderId)
                    .HasColumnName("ProviderID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ProviderName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Remarks)
                    .HasMaxLength(2500)
                    .IsUnicode(false);

                entity.Property(e => e.RequestAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.RoomCategory)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Rta)
                    .HasColumnName("RTA")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.TimeOfAdmission)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TimeOfDischarge)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TotalLengthOfStay)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblHospitalPaymentDetails>(entity =>
            {
                entity.HasKey(e => e.PaymentId)
                    .HasName("Pk_tblHospitalPaymentDetails_PaymentID");

                entity.ToTable("tblHospitalPaymentDetails");

                entity.Property(e => e.PaymentId).HasColumnName("PaymentID");

                entity.Property(e => e.ApprovdedDate).HasColumnType("datetime");

                entity.Property(e => e.ApprovedAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.PaidDate).HasColumnType("datetime");

                entity.Property(e => e.SettledAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.Tdsamount)
                    .HasColumnName("TDSAmount")
                    .HasColumnType("numeric(18, 0)");

                entity.Property(e => e.TotalRequestedAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.UtrnumberChequeNumber)
                    .HasColumnName("UTRNumber_ChequeNumber")
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblHospitalPaymentDetails)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblHospitalPaymentDetails_HospitalDetailsID");
            });

            modelBuilder.Entity<TblHospitalQuery>(entity =>
            {
                entity.HasKey(e => e.QueryId)
                    .HasName("Pk_tblHospitalQuery_QueryID");

                entity.ToTable("tblHospitalQuery");

                entity.Property(e => e.QueryId).HasColumnName("QueryID");

                entity.Property(e => e.Createddate).HasColumnType("datetime");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.Query)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.QueryResponce)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Updateddate).HasColumnType("datetime");

                entity.HasOne(d => d.HospitalDetails)
                    .WithMany(p => p.TblHospitalQuery)
                    .HasForeignKey(d => d.HospitalDetailsId)
                    .HasConstraintName("Fk_tblHospitalQuery_HospitalDetailsID");
            });

            modelBuilder.Entity<TblIcd>(entity =>
            {
                entity.HasKey(e => e.Icdid)
                    .HasName("Pk_tblICD_ICDID");

                entity.ToTable("tblICD");

                entity.Property(e => e.Icdid).HasColumnName("ICDID");

                entity.Property(e => e.DiagnosisId).HasColumnName("DiagnosisID");

                entity.Property(e => e.Icd)
                    .HasColumnName("ICD")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.HasOne(d => d.Diagnosis)
                    .WithMany(p => p.TblIcd)
                    .HasForeignKey(d => d.DiagnosisId)
                    .HasConstraintName("Fk_tblICD_DiagnosisID");
            });

            modelBuilder.Entity<TblMasPermission>(entity =>
            {
                entity.HasKey(e => e.PermissionId)
                    .HasName("PK__tblMasPe__EFA6FB0F097F5470");

                entity.ToTable("tblMasPermission");

                entity.Property(e => e.PermissionId)
                    .HasColumnName("PermissionID")
                    .ValueGeneratedNever();

                entity.Property(e => e.AppId)
                    .HasColumnName("AppID")
                    .HasMaxLength(128);

                entity.Property(e => e.CreatedBy).HasMaxLength(128);

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ImagePath)
                    .HasMaxLength(2500)
                    .IsUnicode(false);

                entity.Property(e => e.ItemDescription).HasMaxLength(255);

                entity.Property(e => e.ItemType).HasMaxLength(255);

                entity.Property(e => e.MenuId).HasColumnName("MenuID");

                entity.Property(e => e.Url)
                    .HasColumnName("URL")
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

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

            modelBuilder.Entity<TblPcs>(entity =>
            {
                entity.HasKey(e => e.Pcsid)
                    .HasName("Pk_tblPCS_PCSID");

                entity.ToTable("tblPCS");

                entity.Property(e => e.Pcsid).HasColumnName("PCSID");

                entity.Property(e => e.DiagnosisId).HasColumnName("DiagnosisID");

                entity.Property(e => e.Pcs)
                    .HasColumnName("PCS")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .HasMaxLength(200)
                    .IsUnicode(false);

                entity.HasOne(d => d.Diagnosis)
                    .WithMany(p => p.TblPcs)
                    .HasForeignKey(d => d.DiagnosisId)
                    .HasConstraintName("Fk_tblPCS_DiagnosisID");
            });

            modelBuilder.Entity<TblmstClaimstatus>(entity =>
            {
                entity.HasKey(e => e.StatusId)
                    .HasName("PK__tblmstCl__C8EE2043B11C9A60");

                entity.ToTable("tblmstClaimstatus");

                entity.Property(e => e.StatusId)
                    .HasColumnName("StatusID")
                    .ValueGeneratedNever();

                entity.Property(e => e.CholaFinalstatus)
                    .HasColumnName("CholaFINALSTATUS")
                    .HasMaxLength(255);

                entity.Property(e => e.Claimstatus)
                    .HasColumnName("CLAIMSTATUS")
                    .HasMaxLength(255);

                entity.Property(e => e.DashboardId).HasColumnName("DashboardID");

                entity.Property(e => e.DashboardName).HasMaxLength(255);

                entity.Property(e => e.INubeProviderPortalStatus)
                    .HasColumnName("iNubeProviderPortalStatus")
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<TblmstCpt>(entity =>
            {
                entity.HasKey(e => e.Cptid)
                    .HasName("Pk_tblmstCPT_CPTID");

                entity.ToTable("tblmstCPT");

                entity.Property(e => e.Cptid).HasColumnName("CPTID");

                entity.Property(e => e.CptCode)
                    .HasColumnName("CPT_CODE")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.CptDescription)
                    .HasColumnName("CPT_DESCRIPTION")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.CreatedDatetime).HasColumnType("datetime");
            });

            modelBuilder.Entity<TblmstDiagnosis>(entity =>
            {
                entity.HasKey(e => e.DiagnosisId)
                    .HasName("Pk_tblmstDiagnosis_DiagnosisID");

                entity.ToTable("tblmstDiagnosis");

                entity.Property(e => e.DiagnosisId).HasColumnName("DiagnosisID");

                entity.Property(e => e.Diagnosis)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.IsEtiology)
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblmstDoctorQualification>(entity =>
            {
                entity.HasKey(e => e.Dqid)
                    .HasName("Pk_tblmstDoctorQualification_DQID");

                entity.ToTable("tblmstDoctorQualification");

                entity.Property(e => e.Dqid).HasColumnName("DQID");

                entity.Property(e => e.Qualification)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblmstIcd>(entity =>
            {
                entity.HasKey(e => e.Icdid)
                    .HasName("Pk_tblmstICD_ICDID");

                entity.ToTable("tblmstICD");

                entity.Property(e => e.Icdid).HasColumnName("ICDID");

                entity.Property(e => e.AgeRange)
                    .HasColumnName("Age_Range")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ChapterDesc)
                    .HasColumnName("Chapter_Desc")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ChapterNo)
                    .HasColumnName("Chapter_No")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Comment)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Gender)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.GroupCode)
                    .HasColumnName("Group_Code")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.GroupDesc)
                    .HasColumnName("Group_Desc")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Icd103Code)
                    .HasColumnName("ICD10_3_Code")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Icd103CodeDesc)
                    .HasColumnName("ICD10_3_Code_Desc")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Icd10Code)
                    .HasColumnName("ICD10_Code")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.SaEndDate)
                    .HasColumnName("SA-End_Date")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.SaRevisionHistory)
                    .HasColumnName("SA_Revision_History")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.SaStartDate)
                    .HasColumnName("SA_Start_Date")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ValidIcd10Asterisk)
                    .HasColumnName("Valid_ICD10_Asterisk")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ValidIcd10ClinicalUse)
                    .HasColumnName("Valid_ICD10_ClinicalUse")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ValidIcd10Dagger)
                    .HasColumnName("Valid_ICD10_Dagger")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ValidIcd10Primary)
                    .HasColumnName("Valid_ICD10_Primary")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.ValidIcd10Sequelae)
                    .HasColumnName("Valid_ICD10_Sequelae")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.WhoEndDate)
                    .HasColumnName("WHO_End_date")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.WhoFullDesc)
                    .HasColumnName("WHO_Full_Desc")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.WhoRivisionHistory)
                    .HasColumnName("WHO_Rivision_History")
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.WhoStartDate)
                    .HasColumnName("WHO_Start_date")
                    .HasMaxLength(500)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblmstPcs>(entity =>
            {
                entity.HasKey(e => e.Pcsid)
                    .HasName("Pk_tblmstPCS_PCSID");

                entity.ToTable("tblmstPCS");

                entity.Property(e => e.Pcsid).HasColumnName("PCSID");

                entity.Property(e => e.PcsCode)
                    .HasColumnName("PCS_CODE")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.PcsDescription)
                    .HasColumnName("PCS_DESCRIPTION")
                    .HasMaxLength(500)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblmstPed>(entity =>
            {
                entity.HasKey(e => e.Pedid)
                    .HasName("Pk_tblmstPED_PEDID");

                entity.ToTable("tblmstPED");

                entity.Property(e => e.Pedid).HasColumnName("PEDID");

                entity.Property(e => e.Ped)
                    .HasColumnName("PED")
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblmstRoomType>(entity =>
            {
                entity.HasKey(e => e.RoomTypeId)
                    .HasName("Pk_tblmstRoomType_RoomTypeID");

                entity.ToTable("tblmstRoomType");

                entity.Property(e => e.RoomTypeId).HasColumnName("RoomTypeID");

                entity.Property(e => e.RoomType)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblmstScreenValidator>(entity =>
            {
                entity.ToTable("tblmstScreenValidator");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.DashBoard).HasMaxLength(255);

                entity.Property(e => e.Isactive).HasColumnName("ISActive");

                entity.Property(e => e.Items).HasMaxLength(255);

                entity.Property(e => e.Path)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Stage).HasMaxLength(255);
            });

            modelBuilder.Entity<TblmstStateRegCouncil>(entity =>
            {
                entity.HasKey(e => e.Srcid)
                    .HasName("Pk_tblmstStateRegCouncil_SRCID");

                entity.ToTable("tblmstStateRegCouncil");

                entity.Property(e => e.Srcid).HasColumnName("SRCID");

                entity.Property(e => e.MedicalCouncil)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.StateName)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TblmstTreatmentType>(entity =>
            {
                entity.HasKey(e => e.TreatmentTypeId)
                    .HasName("Pk_tblmstTreatmentType_TreatmentTypeID");

                entity.ToTable("tblmstTreatmentType");

                entity.Property(e => e.TreatmentTypeId).HasColumnName("TreatmentTypeID");

                entity.Property(e => e.TreatmentType)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Tblmstdocuments>(entity =>
            {
                entity.ToTable("tblmstdocuments");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .ValueGeneratedNever();

                entity.Property(e => e.DocumentName).HasMaxLength(255);

                entity.Property(e => e.Isactive).HasColumnName("ISActive");
            });

            modelBuilder.Entity<Tblmstotcproducts>(entity =>
            {
                entity.ToTable("tblmstotcproducts");

                entity.Property(e => e.Id)
                    .HasColumnType("numeric(18, 0)")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.CreatedDate).HasColumnType("datetime");

                entity.Property(e => e.ProductCode)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VmGetDashBoardCount>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VM_GetDashBoardCount");

                entity.Property(e => e.DashBoardName)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VmGetDashBoardDetails>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VM_GetDashBoardDetails");

                entity.Property(e => e.AdmissionDate).HasColumnType("date");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimStatus)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Dischargedate).HasColumnType("date");

                entity.Property(e => e.HospitalDetailsId).HasColumnName("HospitalDetailsID");

                entity.Property(e => e.MemberId)
                    .HasColumnName("MemberID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PatientName)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VmUspClaimSearch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VM_USP_ClaimSearch");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Doa)
                    .HasColumnName("DOA")
                    .HasColumnType("date");

                entity.Property(e => e.Dod)
                    .HasColumnName("DOD")
                    .HasColumnType("date");

                entity.Property(e => e.MemberId)
                    .HasColumnName("MemberID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PatientName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VmUspPaymentSearch>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VM_USP_PaymentSearch");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimType)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.PatientName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyEndDate).HasColumnType("datetime");

                entity.Property(e => e.PolicyStartDate).HasColumnType("datetime");

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VmUspPaymentSearchPendingDownload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VM_USP_PaymentSearchPendingDownload");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimReceiptDate).HasColumnType("datetime");

                entity.Property(e => e.ClaimType)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimantName)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Doa)
                    .HasColumnName("DOA")
                    .HasColumnType("date");

                entity.Property(e => e.Dod)
                    .HasColumnName("DOD")
                    .HasColumnType("date");

                entity.Property(e => e.EmployeeId)
                    .IsRequired()
                    .HasColumnName("EmployeeID")
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.MemberId)
                    .HasColumnName("MemberID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyEndDate).HasColumnType("datetime");

                entity.Property(e => e.PolicyHolderName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyNumber)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyStartDate).HasColumnType("datetime");

                entity.Property(e => e.ProviderName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<VmUspPaymentSearchReconciliationDownload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VM_USP_PaymentSearchReconciliationDownload");

                entity.Property(e => e.Age)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.AilmentCode)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.AilmentInfo)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ApprovedAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimType)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Doa)
                    .HasColumnName("DOA")
                    .HasColumnType("date");

                entity.Property(e => e.Dod)
                    .HasColumnName("DOD")
                    .HasColumnType("date");

                entity.Property(e => e.EmployeeCode)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.EmployeeName)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.MemberId)
                    .HasColumnName("MemberID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PatientName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyEndDate).HasColumnType("datetime");

                entity.Property(e => e.PolicyHolderName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyNumber)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyStartDate).HasColumnType("datetime");

                entity.Property(e => e.ProviderName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ReceivedDate).HasColumnType("datetime");

                entity.Property(e => e.RelationShip)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.TotalRequestedAmount).HasColumnType("numeric(18, 0)");
            });

            modelBuilder.Entity<VmUspPaymentSearchpaidDownload>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("VM_USP_PaymentSearchpaidDownload");

                entity.Property(e => e.Age)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.AilmentCode)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.AilmentInfo)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimNo)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimType)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.ClaimantName)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Doa)
                    .HasColumnName("DOA")
                    .HasColumnType("date");

                entity.Property(e => e.Dod)
                    .HasColumnName("DOD")
                    .HasColumnType("date");

                entity.Property(e => e.EmployeeCode)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.EmployeeName)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.HospitalId)
                    .HasColumnName("HospitalID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.MemberId)
                    .HasColumnName("MemberID")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PaidDate).HasColumnType("datetime");

                entity.Property(e => e.PolicyEndDate).HasColumnType("datetime");

                entity.Property(e => e.PolicyHolderName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyNumber)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PolicyStartDate).HasColumnType("datetime");

                entity.Property(e => e.ProviderName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ReceivedDate).HasColumnType("datetime");

                entity.Property(e => e.RelationShip)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.SettledAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.SettledDate).HasColumnType("datetime");

                entity.Property(e => e.TotalRequestedAmount).HasColumnType("numeric(18, 0)");

                entity.Property(e => e.Utrnumber)
                    .HasColumnName("UTRNumber")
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
