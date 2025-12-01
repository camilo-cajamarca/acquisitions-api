using ApiNet10.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace ApiNet10.Infrastructure.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20251129183611_InitialCreate")]
partial class InitialCreate
{
    /// <inheritdoc />
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("ApiNet10.Domain.Entities.Acquisition", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<DateTime>("AcquisitionDate")
                    .HasColumnType("datetime2");

                b.Property<decimal>("Budget")
                    .HasColumnType("decimal(18,2)");

                b.Property<DateTime>("CreatedAt")
                    .HasColumnType("datetime2");

                b.Property<string>("Documentation")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

                b.Property<bool>("IsActive")
                    .HasColumnType("bit");

                b.Property<string>("Provider")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<int>("Quantity")
                    .HasColumnType("int");

                b.Property<string>("ServiceType")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<decimal>("TotalValue")
                    .HasColumnType("decimal(18,2)");

                b.Property<string>("Unit")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<decimal>("UnitValue")
                    .HasColumnType("decimal(18,2)");

                b.Property<DateTime>("UpdatedAt")
                    .HasColumnType("datetime2");

                b.HasKey("Id");

                b.HasIndex("AcquisitionDate");

                b.HasIndex("IsActive");

                b.ToTable("Acquisitions");
            });

        modelBuilder.Entity("ApiNet10.Domain.Entities.AcquisitionHistory", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<DateTime>("AcquisitionDate")
                    .HasColumnType("datetime2");

                b.Property<int>("AcquisitionId")
                    .HasColumnType("int");

                b.Property<decimal>("Budget")
                    .HasColumnType("decimal(18,2)");

                b.Property<DateTime>("ChangeDate")
                    .HasColumnType("datetime2");

                b.Property<string>("ChangeType")
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnType("nvarchar(50)");

                b.Property<string>("Documentation")
                    .IsRequired()
                    .HasMaxLength(500)
                    .HasColumnType("nvarchar(500)");

                b.Property<string>("Provider")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<int>("Quantity")
                    .HasColumnType("int");

                b.Property<string>("ServiceType")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<decimal>("TotalValue")
                    .HasColumnType("decimal(18,2)");

                b.Property<string>("Unit")
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<decimal>("UnitValue")
                    .HasColumnType("decimal(18,2)");

                b.HasKey("Id");

                b.HasIndex("AcquisitionId");

                b.HasIndex("ChangeDate");

                b.ToTable("AcquisitionHistory");
            });

        modelBuilder.Entity("ApiNet10.Domain.Entities.AcquisitionHistory", b =>
            {
                b.HasOne("ApiNet10.Domain.Entities.Acquisition", "Acquisition")
                    .WithMany("History")
                    .HasForeignKey("AcquisitionId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Acquisition");
            });

        modelBuilder.Entity("ApiNet10.Domain.Entities.Acquisition", b =>
            {
                b.Navigation("History");
            });
#pragma warning restore 612, 618
    }
}
