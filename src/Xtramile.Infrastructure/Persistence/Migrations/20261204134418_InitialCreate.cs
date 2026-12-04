using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Xtramile.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261204134418_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Countries",
            columns: table => new
            {
                Code = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Countries", x => x.Code);
            });

        migrationBuilder.CreateTable(
            name: "Cities",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                CountryCode = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cities", x => x.Id);
                table.ForeignKey(
                    name: "FK_Cities_Countries_CountryCode",
                    column: x => x.CountryCode,
                    principalTable: "Countries",
                    principalColumn: "Code",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WeatherNotes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                CityId = table.Column<int>(type: "INTEGER", nullable: false),
                Content = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WeatherNotes", x => x.Id);
                table.ForeignKey(
                    name: "FK_WeatherNotes_Cities_CityId",
                    column: x => x.CityId,
                    principalTable: "Cities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.InsertData(
            table: "Countries",
            columns: new[] { "Code", "Name" },
            values: new object[,]
            {
                { "AU", "Australia" },
                { "CN", "China" },
                { "DE", "Germany" },
                { "FR", "France" },
                { "GB", "United Kingdom" },
                { "ID", "Indonesia" },
                { "IN", "India" },
                { "JP", "Japan" },
                { "KR", "South Korea" },
                { "MY", "Malaysia" },
                { "NZ", "New Zealand" },
                { "PH", "Philippines" },
                { "SG", "Singapore" },
                { "TH", "Thailand" },
                { "US", "United States" },
                { "VN", "Vietnam" }
            });

        migrationBuilder.InsertData(
            table: "Cities",
            columns: new[] { "Id", "CountryCode", "Name" },
            values: new object[,]
            {
                { 1, "ID", "Jakarta" },
                { 2, "ID", "Bandung" },
                { 3, "ID", "Surabaya" },
                { 4, "ID", "Medan" },
                { 5, "ID", "Denpasar" },
                { 6, "MY", "Kuala Lumpur" },
                { 7, "MY", "George Town" },
                { 8, "MY", "Johor Bahru" },
                { 9, "MY", "Ipoh" },
                { 10, "MY", "Kota Kinabalu" },
                { 11, "SG", "Singapore" },
                { 12, "TH", "Bangkok" },
                { 13, "TH", "Chiang Mai" },
                { 14, "TH", "Phuket" },
                { 15, "TH", "Pattaya" },
                { 16, "TH", "Khon Kaen" },
                { 17, "VN", "Hanoi" },
                { 18, "VN", "Ho Chi Minh City" },
                { 19, "VN", "Da Nang" },
                { 20, "VN", "Hue" },
                { 21, "VN", "Can Tho" },
                { 22, "PH", "Manila" },
                { 23, "PH", "Cebu City" },
                { 24, "PH", "Davao City" },
                { 25, "PH", "Quezon City" },
                { 26, "PH", "Iloilo City" },
                { 27, "JP", "Tokyo" },
                { 28, "JP", "Osaka" },
                { 29, "JP", "Kyoto" },
                { 30, "JP", "Sapporo" },
                { 31, "JP", "Fukuoka" },
                { 32, "KR", "Seoul" },
                { 33, "KR", "Busan" },
                { 34, "KR", "Incheon" },
                { 35, "KR", "Daegu" },
                { 36, "KR", "Jeju City" },
                { 37, "CN", "Beijing" },
                { 38, "CN", "Shanghai" },
                { 39, "CN", "Guangzhou" },
                { 40, "CN", "Shenzhen" },
                { 41, "CN", "Chengdu" },
                { 42, "IN", "Mumbai" },
                { 43, "IN", "Delhi" },
                { 44, "IN", "Bengaluru" },
                { 45, "IN", "Chennai" },
                { 46, "IN", "Kolkata" },
                { 47, "AU", "Sydney" },
                { 48, "AU", "Melbourne" },
                { 49, "AU", "Brisbane" },
                { 50, "AU", "Perth" },
                { 51, "AU", "Adelaide" },
                { 52, "NZ", "Auckland" },
                { 53, "NZ", "Wellington" },
                { 54, "NZ", "Christchurch" },
                { 55, "NZ", "Hamilton" },
                { 56, "NZ", "Dunedin" },
                { 57, "US", "New York" },
                { 58, "US", "Los Angeles" },
                { 59, "US", "Chicago" },
                { 60, "US", "Houston" },
                { 61, "US", "Seattle" },
                { 62, "GB", "London" },
                { 63, "GB", "Manchester" },
                { 64, "GB", "Birmingham" },
                { 65, "GB", "Edinburgh" },
                { 66, "GB", "Glasgow" },
                { 67, "DE", "Berlin" },
                { 68, "DE", "Munich" },
                { 69, "DE", "Hamburg" },
                { 70, "DE", "Cologne" },
                { 71, "DE", "Frankfurt" },
                { 72, "FR", "Paris" },
                { 73, "FR", "Marseille" },
                { 74, "FR", "Lyon" },
                { 75, "FR", "Toulouse" },
                { 76, "FR", "Nice" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cities_CountryCode_Name",
            table: "Cities",
            columns: new[] { "CountryCode", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_Cities_Name",
            table: "Cities",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_WeatherNotes_CityId_CreatedAtUtc",
            table: "WeatherNotes",
            columns: new[] { "CityId", "CreatedAtUtc" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "WeatherNotes");

        migrationBuilder.DropTable(
            name: "Cities");

        migrationBuilder.DropTable(
            name: "Countries");
    }
}
