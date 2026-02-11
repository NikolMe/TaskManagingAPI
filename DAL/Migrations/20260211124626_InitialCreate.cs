using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_TodoLists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_TodoLists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_TodoLists_tbl_Users_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "tbl_Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_TodoTasks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                    ListId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_TodoTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tbl_TodoTasks_tbl_TodoLists_ListId",
                        column: x => x.ListId,
                        principalTable: "tbl_TodoLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tbl_UserAvailableLists",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ListId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_UserAvailableLists", x => new { x.UserId, x.ListId });
                    table.ForeignKey(
                        name: "FK_tbl_UserAvailableLists_tbl_TodoLists_ListId",
                        column: x => x.ListId,
                        principalTable: "tbl_TodoLists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tbl_UserAvailableLists_tbl_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "tbl_Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tbl_Users",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("3f8d9e1b-6c4a-4b2e-8d7f-1a2b3c4d5e6f"), "Test User 2" },
                    { new Guid("7e2b1c7a-2e2a-4c7e-9b6a-8e3f2a1b4c5d"), "Test User 1" },
                    { new Guid("9a1b2c3d-4e5f-6a7b-8c9d-0e1f2a3b4c5d"), "Test User 3" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_TodoLists_OwnerId",
                table: "tbl_TodoLists",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_TodoTasks_ListId",
                table: "tbl_TodoTasks",
                column: "ListId");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_UserAvailableLists_ListId",
                table: "tbl_UserAvailableLists",
                column: "ListId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_TodoTasks");

            migrationBuilder.DropTable(
                name: "tbl_UserAvailableLists");

            migrationBuilder.DropTable(
                name: "tbl_TodoLists");

            migrationBuilder.DropTable(
                name: "tbl_Users");
        }
    }
}
