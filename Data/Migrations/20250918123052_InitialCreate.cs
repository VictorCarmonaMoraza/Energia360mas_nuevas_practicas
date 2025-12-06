using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnergyTypes",
                columns: table => new
                {
                    EnergyTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "varchar(500)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnergyTypes", x => x.EnergyTypeId);
                });

            migrationBuilder.CreateTable(
                name: "RenewableEnergyConsumptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HourlyConsumption = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DailyConsumption = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyConsumption = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    YearlyConsumption = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RenewableEnergyConsumptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RenewableEnergyPlant",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "varchar(50)", nullable: false),
                    EnergyTypeId = table.Column<int>(type: "int", nullable: false),
                    Country = table.Column<string>(type: "varchar(50)", nullable: false),
                    CityOrRegion = table.Column<string>(type: "varchar(50)", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    InstalledCapacity = table.Column<double>(type: "float", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Owner = table.Column<string>(type: "varchar(50)", nullable: false),
                    Status = table.Column<string>(type: "varchar(50)", nullable: false),
                    EstimatedAnnualProduction = table.Column<double>(type: "float", nullable: false),
                    EmissionsAvoided = table.Column<double>(type: "float", nullable: false),
                    ConstructionCost = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    NumberOfUnits = table.Column<int>(type: "int", nullable: false),
                    CapacityFactor = table.Column<double>(type: "float", nullable: false),
                    TechnologyProvider = table.Column<string>(type: "varchar(50)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    History = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RenewableEnergyPlant", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameUser = table.Column<string>(type: "varchar(20)", nullable: false),
                    PasswordHash = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    PasswordSalt = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RenewableEnergyDataHistorys",
                columns: table => new
                {
                    HistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlantId = table.Column<int>(type: "int", nullable: false),
                    RecordDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EstimatedAnnualProduction = table.Column<double>(type: "float", nullable: false),
                    EmissionsAvoided = table.Column<double>(type: "float", nullable: false),
                    ConstructionCostAmpliacion = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NumberOfUnits = table.Column<int>(type: "int", nullable: false),
                    CapacityFactor = table.Column<double>(type: "float", nullable: false),
                    TechnologyProvider = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    RenewableEnergyPlantId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RenewableEnergyDataHistorys", x => x.HistoryId);
                    table.ForeignKey(
                        name: "FK_RenewableEnergyDataHistorys_RenewableEnergyPlant_RenewableEnergyPlantId",
                        column: x => x.RenewableEnergyPlantId,
                        principalTable: "RenewableEnergyPlant",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RenewableEnergyDataHistorys_RenewableEnergyPlantId",
                table: "RenewableEnergyDataHistorys",
                column: "RenewableEnergyPlantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnergyTypes");

            migrationBuilder.DropTable(
                name: "RenewableEnergyConsumptions");

            migrationBuilder.DropTable(
                name: "RenewableEnergyDataHistorys");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "RenewableEnergyPlant");
        }
    }
}
