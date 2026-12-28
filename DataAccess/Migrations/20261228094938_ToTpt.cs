using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.API.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261228094938_ToTpt : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Course",
            table: "Members");

        migrationBuilder.DropColumn(
            name: "Department",
            table: "Members");

        migrationBuilder.DropColumn(
            name: "University",
            table: "Members");

        migrationBuilder.AlterColumn<string>(
            name: "Discriminator",
            table: "Members",
            type: "character varying(8)",
            maxLength: 8,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(8)",
            oldMaxLength: 8);

        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                University = table.Column<string>(type: "text", nullable: false),
                Course = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.Id);
                table.ForeignKey(
                    name: "FK_Students_Members_Id",
                    column: x => x.Id,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Teachers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                Department = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Teachers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Teachers_Members_Id",
                    column: x => x.Id,
                    principalTable: "Members",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Students");

        migrationBuilder.DropTable(
            name: "Teachers");

        migrationBuilder.AlterColumn<string>(
            name: "Discriminator",
            table: "Members",
            type: "character varying(8)",
            maxLength: 8,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "character varying(8)",
            oldMaxLength: 8,
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Course",
            table: "Members",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Department",
            table: "Members",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "University",
            table: "Members",
            type: "text",
            nullable: true);
    }
}
