using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace _3_4.Models;

public partial class Ispr2525KazadaevNvModulContext : DbContext
{
    public Ispr2525KazadaevNvModulContext()
    {
    }

    public Ispr2525KazadaevNvModulContext(DbContextOptions<Ispr2525KazadaevNvModulContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<CsharpCodeStorage> CsharpCodeStorages { get; set; }

    public virtual DbSet<ExamAnswer> ExamAnswers { get; set; }

    public virtual DbSet<MyCsharpExamCode> MyCsharpExamCodes { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductType> ProductTypes { get; set; }

    public virtual DbSet<SellHiistory> SellHiistories { get; set; }

    public virtual DbSet<Seller> Sellers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=cfif31.ru;username=ISPr25-25_KazadaevNV;password=ISPr25-25_KazadaevNV;database=ISPr25-25_KazadaevNV_Modul", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.45-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientId).HasName("PRIMARY");

            entity.Property(e => e.ClientId).HasColumnName("Client_Id");
            entity.Property(e => e.ClientFirstName)
                .HasMaxLength(64)
                .HasColumnName("Client_FirstName");
            entity.Property(e => e.ClientLastName)
                .HasMaxLength(64)
                .HasColumnName("Client_LastName");
            entity.Property(e => e.ClientPhone).HasColumnName("Client_Phone");
            entity.Property(e => e.CliientMiddleName)
                .HasMaxLength(64)
                .HasColumnName("Cliient_MiddleName");
        });

        modelBuilder.Entity<CsharpCodeStorage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("csharp_code_storage");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CodeText).HasColumnName("code_text");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.FormName)
                .HasMaxLength(100)
                .HasColumnName("form_name");
        });

        modelBuilder.Entity<ExamAnswer>(entity =>
        {
            entity.HasKey(e => e.BlockId).HasName("PRIMARY");

            entity.ToTable("exam_answers");

            entity.Property(e => e.BlockId)
                .ValueGeneratedNever()
                .HasColumnName("block_id");
            entity.Property(e => e.CodeBlock)
                .HasColumnType("text")
                .HasColumnName("code_block");
        });

        modelBuilder.Entity<MyCsharpExamCode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("my_csharp_exam_code", tb => tb.HasComment("Таблица для хранения кода C# с экзамена"));

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp")
                .HasColumnName("created_at");
            entity.Property(e => e.FileName)
                .HasMaxLength(150)
                .HasColumnName("file_name");
            entity.Property(e => e.FullCode).HasColumnName("full_code");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PRIMARY");

            entity.HasIndex(e => e.ProductTypeId, "FK_Product_TypeId_idx");

            entity.Property(e => e.ProductId).HasColumnName("Product_Id");
            entity.Property(e => e.ProcuctMinCount)
                .HasPrecision(10)
                .HasColumnName("Procuct_MinCount");
            entity.Property(e => e.ProductName)
                .HasMaxLength(64)
                .HasColumnName("Product_Name");
            entity.Property(e => e.ProductTypeId).HasColumnName("Product_TypeId");
            entity.Property(e => e.ProduictPrice).HasColumnName("Produict_Price");

            entity.HasOne(d => d.ProductType).WithMany(p => p.Products)
                .HasForeignKey(d => d.ProductTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_TypeId");
        });

        modelBuilder.Entity<ProductType>(entity =>
        {
            entity.HasKey(e => e.PiroductTypeId).HasName("PRIMARY");

            entity.ToTable("ProductType");

            entity.Property(e => e.PiroductTypeId).HasColumnName("PiroductType_Id");
            entity.Property(e => e.ProductTypeName)
                .HasMaxLength(64)
                .HasColumnName("ProductType_Name");
        });

        modelBuilder.Entity<SellHiistory>(entity =>
        {
            entity.HasKey(e => e.SellHiistoryId).HasName("PRIMARY");

            entity.ToTable("SellHiistory");

            entity.HasIndex(e => e.SellHiistoryClientId, "FK_SellHiistory_Client_Id_idx");

            entity.HasIndex(e => e.SellHiistoryProductId, "FK_SellHiistory_Product_Id_idx");

            entity.HasIndex(e => e.SellHiistorySellerId, "FK_SellHiistory_Seller_Id_idx");

            entity.Property(e => e.SellHiistoryId)
                .ValueGeneratedNever()
                .HasColumnName("SellHiistory_Id");
            entity.Property(e => e.SellHiistoryClientId).HasColumnName("SellHiistory_Client_Id");
            entity.Property(e => e.SellHiistoryDateTime)
                .HasColumnType("datetime")
                .HasColumnName("SellHiistory_DateTime");
            entity.Property(e => e.SellHiistoryProductId).HasColumnName("SellHiistory_Product_Id");
            entity.Property(e => e.SellHiistorySellerId).HasColumnName("SellHiistory_Seller_Id");

            entity.HasOne(d => d.SellHiistoryClient).WithMany(p => p.SellHiistories)
                .HasForeignKey(d => d.SellHiistoryClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SellHiistory_Client_Id");

            entity.HasOne(d => d.SellHiistoryProduct).WithMany(p => p.SellHiistories)
                .HasForeignKey(d => d.SellHiistoryProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SellHiistory_Product_Id");

            entity.HasOne(d => d.SellHiistorySeller).WithMany(p => p.SellHiistories)
                .HasForeignKey(d => d.SellHiistorySellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SellHiistory_Seller_Id");
        });

        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(e => e.SellerId).HasName("PRIMARY");

            entity.Property(e => e.SellerId).HasColumnName("Seller_Id");
            entity.Property(e => e.SellerFirstName)
                .HasMaxLength(64)
                .HasColumnName("Seller_FirstName");
            entity.Property(e => e.SellerLastName)
                .HasMaxLength(64)
                .HasColumnName("Seller_LastName");
            entity.Property(e => e.SellerLogin)
                .HasMaxLength(64)
                .HasColumnName("Seller_Login");
            entity.Property(e => e.SellerMiddleName)
                .HasMaxLength(64)
                .HasColumnName("Seller_MiddleName");
            entity.Property(e => e.SellerPassword)
                .HasMaxLength(64)
                .HasColumnName("Seller_Password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
