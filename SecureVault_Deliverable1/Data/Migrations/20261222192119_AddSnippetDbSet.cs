using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecureVault_Deliverable1.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSnippetDbSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Snippets",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiresAt",
                table: "Snippets",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Snippets");

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "Snippets");
        }
    }
}