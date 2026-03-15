using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GalleryBusiness.Migrations
{
    /// <inheritdoc />
    public partial class InitDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 16, 1, 52, 55, 4, DateTimeKind.Local).AddTicks(4547));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 16, 1, 52, 55, 4, DateTimeKind.Local).AddTicks(4552));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 16, 1, 52, 54, 789, DateTimeKind.Local).AddTicks(8777), "$2a$11$WvZI2WMChV25CpYHC4Dosugp.j5UjRO56uBC2povdseaoxWbgc3w2" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 16, 1, 52, 55, 4, DateTimeKind.Local).AddTicks(3354), "$2a$11$avUQQ8y4SG0meZ/04pS4Ce0ZPwUkwnHUWfNCr9xIUw783HQE.ihlu" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 20, 17, 36, 256, DateTimeKind.Local).AddTicks(5358));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "ID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 15, 20, 17, 36, 256, DateTimeKind.Local).AddTicks(5362));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 15, 20, 17, 36, 143, DateTimeKind.Local).AddTicks(8082), "$2a$11$TWPvxAWvTc4SeBqKdzS.3OFZiZ2lRltWJvln4cSKQo9HuvDyBtg6y" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Password" },
                values: new object[] { new DateTime(2026, 3, 15, 20, 17, 36, 256, DateTimeKind.Local).AddTicks(4620), "$2a$11$4Cbe2/sDzN3JKWJvjb8uDuIxlGDzo4anPHbC/8ATPOUrBlbrLLqEO" });
        }
    }
}
