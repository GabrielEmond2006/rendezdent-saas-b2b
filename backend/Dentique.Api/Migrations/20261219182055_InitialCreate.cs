using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace RendezDent.Api.Migrations;

/// <inheritdoc />
public partial class _20261219182055_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "OrganizationTable",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrganizationTable", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ClientTable",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                OrganizationId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: false),
                Phone = table.Column<string>(type: "text", nullable: true),
                CompanyName = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExternalId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClientTable", x => x.Id);
                table.ForeignKey(
                    name: "FK_ClientTable_OrganizationTable_OrganizationId",
                    column: x => x.OrganizationId,
                    principalTable: "OrganizationTable",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserTable",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                OrganizationId = table.Column<int>(type: "integer", nullable: false),
                FullName = table.Column<string>(type: "text", nullable: false),
                Email = table.Column<string>(type: "text", nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserTable", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserTable_OrganizationTable_OrganizationId",
                    column: x => x.OrganizationId,
                    principalTable: "OrganizationTable",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "InteractionTable",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ClientId = table.Column<int>(type: "integer", nullable: false),
                UserId = table.Column<int>(type: "integer", nullable: true),
                Type = table.Column<string>(type: "text", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExternalId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InteractionTable", x => x.Id);
                table.ForeignKey(
                    name: "FK_InteractionTable_ClientTable_ClientId",
                    column: x => x.ClientId,
                    principalTable: "ClientTable",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_InteractionTable_UserTable_UserId",
                    column: x => x.UserId,
                    principalTable: "UserTable",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_ClientTable_OrganizationId",
            table: "ClientTable",
            column: "OrganizationId");

        migrationBuilder.CreateIndex(
            name: "IX_InteractionTable_ClientId",
            table: "InteractionTable",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_InteractionTable_UserId",
            table: "InteractionTable",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserTable_OrganizationId",
            table: "UserTable",
            column: "OrganizationId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "InteractionTable");

        migrationBuilder.DropTable(
            name: "ClientTable");

        migrationBuilder.DropTable(
            name: "UserTable");

        migrationBuilder.DropTable(
            name: "OrganizationTable");
    }
}
