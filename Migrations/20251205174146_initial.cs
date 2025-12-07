using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QualityControlApp.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Measurements",
                columns: table => new
                {
                    MeasurementsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Temperature = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Humidity = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Width = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Length = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Depth = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    ProductionLine = table.Column<int>(type: "int", nullable: false),
                    PassFail = table.Column<bool>(type: "bit", nullable: false),
                    TimestampUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapturedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Measurements", x => x.MeasurementsId);
                });

            var testData = new object[25][];
            var users = new[]
            {   
                "Alice", "Bob", "Chloe", "Daniel", "Emma",
                "Ethan", "Grace", "Henry", "Olivia", "Liam"
            };

            for (int i = 0; i < 25; i++)
            {
                testData[i] = new object[]
                {
                    i + 1,                             // MeasurementsId
                    (decimal)(20 + i % 5),             // Temperature
                    (decimal)(40 + (i % 10)),          // Humidity
                    (decimal)(5 + i),                  // Weight
                    (decimal)(10 + i),                 // Width
                    (decimal)(10 + (i * 2)),           // Length
                    (decimal)(5 + (i * 3)),            // Depth
                    (i % 3) + 1,                       // ProductionLine (1,2,3)
                    i % 2 == 0,                        // PassFail alternating true/false
                    DateTime.UtcNow.AddMinutes(-i),    // TimestampUtc
                    users[i % users.Length]            // CapturedBy
                };
            }

            for (int i = 0; i < testData.Length; i++)
            {
                migrationBuilder.InsertData(
                    table: "Measurements",
                    columns: new[]
                    {
                        "MeasurementsId",
                        "Temperature",
                        "Humidity",
                        "Weight",
                        "Width",
                        "Length",
                        "Depth",
                        "ProductionLine",
                        "PassFail",
                        "TimestampUtc",
                        "CapturedBy"
                    },
                    values: testData[i]
                );
            }

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Measurements");
        }
    }
}
