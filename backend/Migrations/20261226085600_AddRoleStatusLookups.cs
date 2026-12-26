using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleStatusLookups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "tickets_status_check",
                table: "tickets");

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("roles_pkey", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    name = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("statuses_pkey", x => x.code);
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "code", "name" },
                values: new object[,]
                {
                    { "Expert", "Технический эксперт" },
                    { "Receiver", "Принимающий" }
                });

            migrationBuilder.InsertData(
                table: "statuses",
                columns: new[] { "code", "name" },
                values: new object[,]
                {
                    { "Cancelled", "Отменена" },
                    { "Closed", "Закрыта" },
                    { "InProgress", "В работе" },
                    { "New", "Новая" }
                });

            migrationBuilder.AddForeignKey(
                name: "tickets_status_fkey",
                table: "tickets",
                column: "status",
                principalTable: "statuses",
                principalColumn: "code");

            migrationBuilder.AddForeignKey(
                name: "users_role_fkey",
                table: "users",
                column: "role",
                principalTable: "roles",
                principalColumn: "code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "tickets_status_fkey",
                table: "tickets");

            migrationBuilder.DropForeignKey(
                name: "users_role_fkey",
                table: "users");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropTable(
                name: "statuses");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Receiver', 'Expert')");

            migrationBuilder.AddCheckConstraint(
                name: "tickets_status_check",
                table: "tickets",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        }
    }
}
