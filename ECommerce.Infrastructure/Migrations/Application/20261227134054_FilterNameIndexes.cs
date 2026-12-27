using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Migrations.Application;

/// <inheritdoc />
public partial class _20261227134054_FilterNameIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Types_Name",
            table: "Types");

        migrationBuilder.DropIndex(
            name: "IX_Brands_Name",
            table: "Brands");

        migrationBuilder.CreateIndex(
            name: "IX_Types_Name",
            table: "Types",
            column: "Name",
            unique: true,
            filter: "[IsDeleted] = 0");

        migrationBuilder.CreateIndex(
            name: "IX_Brands_Name",
            table: "Brands",
            column: "Name",
            unique: true,
            filter: "[IsDeleted] = 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Types_Name",
            table: "Types");

        migrationBuilder.DropIndex(
            name: "IX_Brands_Name",
            table: "Brands");

        migrationBuilder.CreateIndex(
            name: "IX_Types_Name",
            table: "Types",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Brands_Name",
            table: "Brands",
            column: "Name",
            unique: true);
    }
}
