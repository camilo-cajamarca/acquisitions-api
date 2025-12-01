using ApiNet10.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiNet10.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Acquisitions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ServiceType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                AcquisitionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Provider = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Documentation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Acquisitions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AcquisitionHistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AcquisitionId = table.Column<int>(type: "int", nullable: false),
                Budget = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                ServiceType = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TotalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                AcquisitionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Provider = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Documentation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                ChangeDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ChangeType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AcquisitionHistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_AcquisitionHistory_Acquisitions_AcquisitionId",
                    column: x => x.AcquisitionId,
                    principalTable: "Acquisitions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AcquisitionHistory_AcquisitionId",
            table: "AcquisitionHistory",
            column: "AcquisitionId");

        migrationBuilder.CreateIndex(
            name: "IX_AcquisitionHistory_ChangeDate",
            table: "AcquisitionHistory",
            column: "ChangeDate");

        migrationBuilder.CreateIndex(
            name: "IX_Acquisitions_AcquisitionDate",
            table: "Acquisitions",
            column: "AcquisitionDate");

        migrationBuilder.CreateIndex(
            name: "IX_Acquisitions_IsActive",
            table: "Acquisitions",
            column: "IsActive");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AcquisitionHistory");

        migrationBuilder.DropTable(
            name: "Acquisitions");
    }
}
