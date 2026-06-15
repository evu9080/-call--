using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace АРМ_оператор_call_центра.Models
{
    public partial class CallCenterDBContext : DbContext
    {
        public CallCenterDBContext()
        {
        }

        public CallCenterDBContext(DbContextOptions<CallCenterDBContext> options)
            : base(options)
        {
        }

        public virtual DbSet<AuthLog> AuthLog { get; set; }
        public virtual DbSet<CallNotes> CallNotes { get; set; }
        public virtual DbSet<CallScripts> CallScripts { get; set; }
        public virtual DbSet<CallStatuses> CallStatuses { get; set; }
        public virtual DbSet<CallTypes> CallTypes { get; set; }
        public virtual DbSet<Calls> Calls { get; set; }
        public virtual DbSet<Clients> Clients { get; set; }
        public virtual DbSet<EscalationStatuses> EscalationStatuses { get; set; }
        public virtual DbSet<Escalations> Escalations { get; set; }
        public virtual DbSet<Operators> Operators { get; set; }
        public virtual DbSet<Roles> Roles { get; set; }
        public virtual DbSet<ScriptCategories> ScriptCategories { get; set; }
        public virtual DbSet<Scripts> Scripts { get; set; }
        public virtual DbSet<VwCallJournal> VwCallJournal { get; set; }
        public virtual DbSet<VwEscalationJournal> VwEscalationJournal { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseSqlServer("Server=LUNNEN\\MSSQLSERVERGENY;Database=CallCenterDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AuthOperatorResult>(entity =>
                            entity.HasNoKey());
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<VwCallJournal>().HasNoKey();
            modelBuilder.Entity<VwEscalationJournal>().HasNoKey();


            modelBuilder.Entity<CallNotes>(entity =>
            {
                entity.HasKey(e => e.NoteId);

                entity.Property(e => e.NoteId).HasColumnName("NoteID");

                entity.Property(e => e.CallId).HasColumnName("CallID");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.NoteText).IsRequired();

                entity.Property(e => e.OperatorId).HasColumnName("OperatorID");

                entity.HasOne(d => d.Call)
                    .WithMany(p => p.CallNotes)
                    .HasForeignKey(d => d.CallId)
                    .HasConstraintName("FK_CallNotes_Call");

                entity.HasOne(d => d.Operator)
                    .WithMany(p => p.CallNotes)
                    .HasForeignKey(d => d.OperatorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CallNotes_Operator");
            });

            modelBuilder.Entity<CallScripts>(entity =>
            {
                entity.HasKey(e => e.CallScriptId);

                entity.Property(e => e.CallScriptId).HasColumnName("CallScriptID");

                entity.Property(e => e.CallId).HasColumnName("CallID");

                entity.Property(e => e.ScriptId).HasColumnName("ScriptID");

                entity.Property(e => e.UsedAt).HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.Call)
                    .WithMany(p => p.CallScripts)
                    .HasForeignKey(d => d.CallId)
                    .HasConstraintName("FK_CallScripts_Call");

                entity.HasOne(d => d.Script)
                    .WithMany(p => p.CallScripts)
                    .HasForeignKey(d => d.ScriptId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CallScripts_Script");
            });

            modelBuilder.Entity<CallStatuses>(entity =>
            {
                entity.HasKey(e => e.StatusId);

                entity.HasIndex(e => e.StatusName)
                    .HasName("UQ_CallStatuses")
                    .IsUnique();

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.StatusName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<CallTypes>(entity =>
            {
                entity.HasKey(e => e.TypeId);

                entity.Property(e => e.TypeId).HasColumnName("TypeID");

                entity.Property(e => e.TypeName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Calls>(entity =>
            {
                entity.HasKey(e => e.CallId);

                entity.HasIndex(e => e.CallStart);

                entity.HasIndex(e => e.ClientId);

                entity.HasIndex(e => e.OperatorId);

                entity.HasIndex(e => e.StatusId);

                entity.Property(e => e.CallId).HasColumnName("CallID");

                entity.Property(e => e.ClientId).HasColumnName("ClientID");

                entity.Property(e => e.Duration).HasComputedColumnSql("(datediff(second,[CallStart],[CallEnd]))");

                entity.Property(e => e.OperatorId).HasColumnName("OperatorID");

                entity.Property(e => e.Result).HasMaxLength(500);

                entity.Property(e => e.StatusId).HasColumnName("StatusID");

                entity.Property(e => e.Subject).HasMaxLength(200);

                entity.Property(e => e.TypeId).HasColumnName("TypeID");

                entity.HasOne(d => d.Client)
                    .WithMany(p => p.Calls)
                    .HasForeignKey(d => d.ClientId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Calls_Client");

                entity.HasOne(d => d.Operator)
                    .WithMany(p => p.Calls)
                    .HasForeignKey(d => d.OperatorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Calls_Operator");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.Calls)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Calls_Status");

                entity.HasOne(d => d.Type)
                    .WithMany(p => p.Calls)
                    .HasForeignKey(d => d.TypeId)
                    .HasConstraintName("FK_Calls_Type");
            });

            modelBuilder.Entity<Clients>(entity =>
            {
                entity.HasKey(e => e.ClientId);

                entity.HasIndex(e => e.Phone)
                    .HasName("UQ_Clients_Phone")
                    .IsUnique();

                entity.Property(e => e.ClientId).HasColumnName("ClientID");

                entity.Property(e => e.Comment).HasMaxLength(500);

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Email).HasMaxLength(100);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(60);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(60);

                entity.Property(e => e.Patronymic).HasMaxLength(60);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(20);
            });

            modelBuilder.Entity<EscalationStatuses>(entity =>
            {
                entity.HasKey(e => e.EscStatusId);

                entity.HasIndex(e => e.EscStatusName)
                    .HasName("UQ_EscalationStatuses")
                    .IsUnique();

                entity.Property(e => e.EscStatusId).HasColumnName("EscStatusID");

                entity.Property(e => e.EscStatusName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Escalations>(entity =>
            {
                entity.HasKey(e => e.EscalationId);

                entity.HasIndex(e => e.CallId);

                entity.Property(e => e.EscalationId).HasColumnName("EscalationID");

                entity.Property(e => e.CallId).HasColumnName("CallID");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.EscStatusId).HasColumnName("EscStatusID");

                entity.Property(e => e.InitiatorId).HasColumnName("InitiatorID");

                entity.Property(e => e.Reason)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Resolution).HasMaxLength(500);

                entity.HasOne(d => d.AssignedToNavigation)
                    .WithMany(p => p.EscalationsAssignedToNavigation)
                    .HasForeignKey(d => d.AssignedTo)
                    .HasConstraintName("FK_Escalations_Assigned");

                entity.HasOne(d => d.Call)
                    .WithMany(p => p.Escalations)
                    .HasForeignKey(d => d.CallId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Escalations_Call");

                entity.HasOne(d => d.EscStatus)
                    .WithMany(p => p.Escalations)
                    .HasForeignKey(d => d.EscStatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Escalations_Status");

                entity.HasOne(d => d.Initiator)
                    .WithMany(p => p.EscalationsInitiator)
                    .HasForeignKey(d => d.InitiatorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Escalations_Initiator");
            });

            modelBuilder.Entity<Operators>(entity =>
            {
                entity.HasKey(e => e.OperatorId);

                entity.HasIndex(e => e.Login)
                    .HasName("UQ_Operators_Login")
                    .IsUnique();

                entity.Property(e => e.OperatorId).HasColumnName("OperatorID");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Email).HasMaxLength(100);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(60);

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(60);

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(256);

                entity.Property(e => e.Patronymic).HasMaxLength(60);

                entity.Property(e => e.Phone).HasMaxLength(20);

                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.Operators)
                    .HasForeignKey(d => d.RoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Operators_Role");
            });

            modelBuilder.Entity<Roles>(entity =>
            {
                entity.HasKey(e => e.RoleId);

                entity.HasIndex(e => e.RoleName)
                    .HasName("UQ_Roles_Name")
                    .IsUnique();

                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.Property(e => e.RoleName)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ScriptCategories>(entity =>
            {
                entity.HasKey(e => e.CategoryId);

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.CategoryName)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Scripts>(entity =>
            {
                entity.HasKey(e => e.ScriptId);

                entity.HasIndex(e => e.ParentId);

                entity.Property(e => e.ScriptId).HasColumnName("ScriptID");

                entity.Property(e => e.CategoryId).HasColumnName("CategoryID");

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.ParentId).HasColumnName("ParentID");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Scripts)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK_Scripts_Category");

                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.InverseParent)
                    .HasForeignKey(d => d.ParentId)
                    .HasConstraintName("FK_Scripts_Parent");
            });

            modelBuilder.Entity<VwCallJournal>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vw_CallJournal");

                entity.Property(e => e.CallId).HasColumnName("CallID");

                entity.Property(e => e.CallStatus)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.CallType).HasMaxLength(100);

                entity.Property(e => e.ClientFullName)
                    .IsRequired()
                    .HasMaxLength(182);

                entity.Property(e => e.ClientPhone)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.OperatorName)
                    .IsRequired()
                    .HasMaxLength(121);

                entity.Property(e => e.Result).HasMaxLength(500);

                entity.Property(e => e.Subject).HasMaxLength(200);
            });

            modelBuilder.Entity<VwEscalationJournal>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vw_EscalationJournal");

                entity.Property(e => e.AssignedToName)
                    .IsRequired()
                    .HasMaxLength(121);

                entity.Property(e => e.CallID).HasColumnName("CallID");

                entity.Property(e => e.ClientName)
                    .IsRequired()
                    .HasMaxLength(121);

                entity.Property(e => e.ClientPhone)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.EscStatus)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.EscalationID).HasColumnName("EscalationID");

                entity.Property(e => e.InitiatorName)
                    .IsRequired()
                    .HasMaxLength(121);

                entity.Property(e => e.Reason)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Resolution).HasMaxLength(500);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
