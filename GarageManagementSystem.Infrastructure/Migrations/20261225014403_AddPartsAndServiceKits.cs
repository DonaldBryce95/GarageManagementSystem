using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GarageManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPartsAndServiceKits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Parts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ServiceKits",
                columns: table => new
                {
                    ServiceKitId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Make = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceKits", x => x.ServiceKitId);
                });

            migrationBuilder.CreateTable(
                name: "ServiceKitParts",
                columns: table => new
                {
                    ServiceKitPartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceKitId = table.Column<int>(type: "int", nullable: false),
                    PartId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceKitParts", x => x.ServiceKitPartId);
                    table.ForeignKey(
                        name: "FK_ServiceKitParts_Parts_PartId",
                        column: x => x.PartId,
                        principalTable: "Parts",
                        principalColumn: "PartId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceKitParts_ServiceKits_ServiceKitId",
                        column: x => x.ServiceKitId,
                        principalTable: "ServiceKits",
                        principalColumn: "ServiceKitId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceKitParts_PartId",
                table: "ServiceKitParts",
                column: "PartId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceKitParts_ServiceKitId",
                table: "ServiceKitParts",
                column: "ServiceKitId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceKitParts");

            migrationBuilder.DropTable(
                name: "ServiceKits");

            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Parts");
        }
    }
}
