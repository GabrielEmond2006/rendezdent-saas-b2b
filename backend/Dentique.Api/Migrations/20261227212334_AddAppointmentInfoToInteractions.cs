using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RendezDent.Api.Migrations;

/// <inheritdoc />
public partial class _20261227212334_AddAppointmentInfoToInteractions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "EndTime",
            table: "InteractionTable",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<DateTime>(
            name: "StartTime",
            table: "InteractionTable",
            type: "timestamp with time zone",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.AddColumn<string>(
            name: "Status",
            table: "InteractionTable",
            type: "text",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "EndTime",
            table: "InteractionTable");

        migrationBuilder.DropColumn(
            name: "StartTime",
            table: "InteractionTable");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "InteractionTable");
    }
}
