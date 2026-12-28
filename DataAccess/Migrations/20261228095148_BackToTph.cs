using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Library.API.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261228095148_BackToTph : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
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

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Members",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldDefaultValueSql: "nextval('\"MemberSequence\"')")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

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

        migrationBuilder.DropSequence(
            name: "MemberSequence");

        migrationBuilder.AddForeignKey(
            name: "FK_Loans_Members_MemberId",
            table: "Loans",
            column: "MemberId",
            principalTable: "Members",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Loans_Members_MemberId",
            table: "Loans");

        migrationBuilder.DropColumn(
            name: "Course",
            table: "Members");

        migrationBuilder.DropColumn(
            name: "Department",
            table: "Members");

        migrationBuilder.DropColumn(
            name: "University",
            table: "Members");

        migrationBuilder.CreateSequence(
            name: "MemberSequence");

        migrationBuilder.AlterColumn<string>(
            name: "Discriminator",
            table: "Members",
            type: "character varying(8)",
            maxLength: 8,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "character varying(8)",
            oldMaxLength: 8);

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Members",
            type: "integer",
            nullable: false,
            defaultValueSql: "nextval('\"MemberSequence\"')",
            oldClrType: typeof(int),
            oldType: "integer")
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"MemberSequence\"')"),
                Discriminator = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Course = table.Column<string>(type: "text", nullable: false),
                University = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Teachers",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false, defaultValueSql: "nextval('\"MemberSequence\"')"),
                Discriminator = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                Department = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Teachers", x => x.Id);
            });
    }
}
