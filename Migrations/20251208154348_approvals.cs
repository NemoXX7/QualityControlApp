using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QualityControlApp.Migrations
{
    /// <inheritdoc />
    public partial class approvals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Approvals",
                columns: table => new
                {
                    ApprovalsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjectName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    ManagerApproved = table.Column<bool>(type: "bit", nullable: false),
                    DirectorApproved = table.Column<bool>(type: "bit", nullable: false),
                    CEOApproved = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CapturedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approvals", x => x.ApprovalsId);
                });

            migrationBuilder.InsertData(
                table: "Approvals",
                columns: new[]
                {
                    "ApprovalsId",
                    "ProjectName",
                    "Amount",
                    "ManagerApproved",
                    "DirectorApproved",
                    "CEOApproved",
                    "Status",
                    "CapturedBy"
                },
                values: new object[,]
                {
                    { 1, "Project Alpha", 8200m, true,  true, true, true, "Liam" },
                    { 2, "Project Bravo", 15000m, true,  true,  false, false, "Olivia" },
                    { 3, "Project Cobalt", 24000m, true, false, false, false, "Henry" },
                    { 4, "Project Delta", 35000m,  false,  false, false, false, "Jeff" },
                    { 5, "Project Ember", 78000m, false,  false,  false,  false,  "Ethan" },
                    { 6, "Project Frost", 90000m,  false, false, false, false, "Emma" },
                    { 7, "Project Glacier", 120000m, false,  false,  false, false, "Daniel" },
                    { 8, "Project Horizon", 340000m, false,  false, false, false, "Chloe" },
                    { 9, "Project Ion", 560000m,  false, false, false, false, "Bob" },
                    {10, "Project Jade", 910000m, false,  false,  false,  false,  "Alice" }
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Approvals");
        }
    }
}
