using Microsoft.EntityFrameworkCore.Migrations;
using System.Runtime.ConstrainedExecution;

#nullable disable

namespace QualityControlApp.Migrations
{
    /// <inheritdoc />
    public partial class users : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "user_account",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_account", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "user_account",
                columns: new[] { "id", "user_name", "password", "role" },
                values: new object[,]
                {
                    { 1, "Alice",  "Pa$$w0rd", "Director" },
                    { 2, "Bob",    "Pa$$w0rd", "Manager" },
                    { 3, "Jeff",  "Pa$$w0rd", "CEO" },
                    { 4, "Daniel", "Pa$$w0rd", "User" },
                    { 5, "Emma",   "Pa$$w0rd", "User" },
                    { 6, "Ethan",  "Pa$$w0rd", "User" },
                    { 7, "Grace",  "Pa$$w0rd", "User" },
                    { 8, "Henry",  "Pa$$w0rd", "User" },
                    { 9, "Olivia", "Pa$$w0rd", "User" },
                    { 10, "Liam",  "Pa$$w0rd", "User" }
                }
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_account");
        }
    }
}
