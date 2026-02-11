using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "tbl_TodoLists",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()",
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.InsertData(
                table: "tbl_Users",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("7cbd55a7-5b09-4fec-b563-fb7969abc0f4"), "Test User 3" },
                    { new Guid("95a8cff9-a7ef-4594-afe2-f31dc25b074e"), "Test User 2" },
                    { new Guid("c2a51a0c-dc19-4b2f-abe9-961922ff1156"), "Test User 1" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tbl_Users",
                keyColumn: "Id",
                keyValue: new Guid("7cbd55a7-5b09-4fec-b563-fb7969abc0f4"));

            migrationBuilder.DeleteData(
                table: "tbl_Users",
                keyColumn: "Id",
                keyValue: new Guid("95a8cff9-a7ef-4594-afe2-f31dc25b074e"));

            migrationBuilder.DeleteData(
                table: "tbl_Users",
                keyColumn: "Id",
                keyValue: new Guid("c2a51a0c-dc19-4b2f-abe9-961922ff1156"));

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "CreatedAt",
                table: "tbl_TodoLists",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone",
                oldDefaultValueSql: "NOW()");
        }
    }
}
