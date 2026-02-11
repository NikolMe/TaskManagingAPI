using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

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
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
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
                    ListId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<ValueTuple<Guid, Guid>>(type: "record", nullable: false)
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
