using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Duyao.VpnList.Migrations
{
    /// <inheritdoc />
    public partial class AddHostnameStar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "vpn_hostname_star",
                columns: table => new
                {
                    id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    host_name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    create_at = table.Column<DateTime>(type: "TEXT", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vpn_hostname_star", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_vpn_hostname_star_host_name",
                table: "vpn_hostname_star",
                column: "host_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "vpn_hostname_star");
        }
    }
}
