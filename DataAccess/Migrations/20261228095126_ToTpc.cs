using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Library.API.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261228095126_ToTpc : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Loans_Members_MemberId",
            table: "Loans");

        migrationBuilder.DropForeignKey(
            name: "FK_Students_Members_Id",
            table: "Students");

        migrationBuilder.DropForeignKey(
            name: "FK_Teachers_Members_Id",
            table: "Teachers");

        migrationBuilder.CreateSequence(
            name: "MemberSequence");

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Teachers",
            type: "integer",
            nullable: false,
            defaultValueSql: "nextval('\"MemberSequence\"')",
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.AddColumn<string>(
            name: "Discriminator",
            table: "Teachers",
            type: "character varying(8)",
            maxLength: 8,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FullName",
            table: "Teachers",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Phone",
            table: "Teachers",
            type: "character varying(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Students",
            type: "integer",
            nullable: false,
            defaultValueSql: "nextval('\"MemberSequence\"')",
            oldClrType: typeof(int),
            oldType: "integer");

        migrationBuilder.AddColumn<string>(
            name: "Discriminator",
            table: "Students",
            type: "character varying(8)",
            maxLength: 8,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FullName",
            table: "Students",
            type: "character varying(150)",
            maxLength: 150,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Phone",
            table: "Students",
            type: "character varying(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Members",
            type: "integer",
            nullable: false,
            defaultValueSql: "nextval('\"MemberSequence\"')",
            oldClrType: typeof(int),
            oldType: "integer")
            .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Discriminator",
            table: "Teachers");

        migrationBuilder.DropColumn(
            name: "FullName",
            table: "Teachers");

        migrationBuilder.DropColumn(
            name: "Phone",
            table: "Teachers");

        migrationBuilder.DropColumn(
            name: "Discriminator",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "FullName",
            table: "Students");

        migrationBuilder.DropColumn(
            name: "Phone",
            table: "Students");

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Teachers",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldDefaultValueSql: "nextval('\"MemberSequence\"')");

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Students",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldDefaultValueSql: "nextval('\"MemberSequence\"')");

        migrationBuilder.AlterColumn<int>(
            name: "Id",
            table: "Members",
            type: "integer",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "integer",
            oldDefaultValueSql: "nextval('\"MemberSequence\"')")
            .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

        migrationBuilder.DropSequence(
            name: "MemberSequence");

        migrationBuilder.AddForeignKey(
            name: "FK_Loans_Members_MemberId",
            table: "Loans",
            column: "MemberId",
            principalTable: "Members",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Students_Members_Id",
            table: "Students",
            column: "Id",
            principalTable: "Members",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Teachers_Members_Id",
            table: "Teachers",
            column: "Id",
            principalTable: "Members",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
