using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace JavaAPI.Models;

public partial class JavaApiContext : DbContext
{
    public JavaApiContext()
    {
    }

    public JavaApiContext(DbContextOptions<JavaApiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminTable> AdminTables { get; set; }

    public virtual DbSet<BankAccountTable> BankAccountTables { get; set; }

    public virtual DbSet<NotificationTable> NotificationTables { get; set; }

    public virtual DbSet<StatementTable> StatementTables { get; set; }

    public virtual DbSet<TransactionTable> TransactionTables { get; set; }

    public virtual DbSet<UserTable> UserTables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=SY\\SQLEXPRESS;Database=JavaAPI;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdminTable>(entity =>
        {
            entity.HasKey(e => e.AdminId);

            entity.ToTable("AdminTable");

            entity.Property(e => e.AdminId).HasColumnName("adminID");
            entity.Property(e => e.Password)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .HasColumnName("userName");
        });

        modelBuilder.Entity<BankAccountTable>(entity =>
        {
            entity.HasKey(e => e.AccountId);

            entity.ToTable("BankAccountTable");

            entity.Property(e => e.AccountId).HasColumnName("accountID");
            entity.Property(e => e.AccountAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("accountAmount");
            entity.Property(e => e.AccountNumber).HasColumnName("accountNumber");
            entity.Property(e => e.AccountPassword)
                .IsUnicode(false)
                .HasColumnName("accountPassword");
            entity.Property(e => e.AccountType)
                .HasMaxLength(50)
                .HasColumnName("accountType");
            entity.Property(e => e.BankName)
                .HasMaxLength(50)
                .HasColumnName("bankName");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.User).WithMany(p => p.BankAccountTables)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_BankAccountTable_UserTable");
        });

        modelBuilder.Entity<NotificationTable>(entity =>
        {
            entity.HasKey(e => e.EmailId).HasName("PK_EmailTable");

            entity.ToTable("NotificationTable");

            entity.Property(e => e.EmailId).HasColumnName("emailID");
            entity.Property(e => e.Timestamp)
                .HasColumnType("datetime")
                .HasColumnName("timestamp");
            entity.Property(e => e.TransactionId).HasColumnName("transactionID");
            entity.Property(e => e.UserId).HasColumnName("userID");

            entity.HasOne(d => d.Transaction).WithMany(p => p.NotificationTables)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK_EmailTable_TransactionTable");

            entity.HasOne(d => d.User).WithMany(p => p.NotificationTables)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_EmailTable_UserTable");
        });

        modelBuilder.Entity<StatementTable>(entity =>
        {
            entity.HasKey(e => e.StatementId);

            entity.ToTable("StatementTable");

            entity.Property(e => e.StatementId).HasColumnName("statementID");
            entity.Property(e => e.AccountId).HasColumnName("accountID");
            entity.Property(e => e.BankName)
                .HasMaxLength(50)
                .HasColumnName("bankName");
            entity.Property(e => e.ClosingBalance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("closingBalance");
            entity.Property(e => e.Month)
                .HasMaxLength(50)
                .HasColumnName("month");
            entity.Property(e => e.OpenningBalance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("openningBalance");
            entity.Property(e => e.TotalDepost)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("totalDepost");
            entity.Property(e => e.TotalWithdraw)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("totalWithdraw");

            entity.HasOne(d => d.Account).WithMany(p => p.StatementTables)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_StatementTable_BankAccountTable");
        });

        modelBuilder.Entity<TransactionTable>(entity =>
        {
            entity.HasKey(e => e.TransactionId);

            entity.ToTable("TransactionTable");

            entity.Property(e => e.TransactionId).HasColumnName("transactionID");
            entity.Property(e => e.AccountId).HasColumnName("accountID");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Receiveraccount).HasColumnName("receiveraccount");
            entity.Property(e => e.Senderaccount).HasColumnName("senderaccount");
            entity.Property(e => e.Timestamp)
                .HasColumnType("datetime")
                .HasColumnName("timestamp");
            entity.Property(e => e.TransactionFee)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("transactionFee");
            entity.Property(e => e.TransactionType)
                .HasMaxLength(50)
                .HasColumnName("transactionType");

            entity.HasOne(d => d.Account).WithMany(p => p.TransactionTables)
                .HasForeignKey(d => d.AccountId)
                .HasConstraintName("FK_TransactionTable_BankAccountTable");
        });

        modelBuilder.Entity<UserTable>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("UserTable");

            entity.Property(e => e.UserId).HasColumnName("userID");
            entity.Property(e => e.Address).HasMaxLength(50);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .HasColumnName("email");
            entity.Property(e => e.Gender).HasMaxLength(50);
            entity.Property(e => e.Nric)
                .HasMaxLength(50)
                .HasColumnName("NRIC");
            entity.Property(e => e.Password)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .HasColumnName("userName");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
