using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RendezDent.Api.Migrations;

/// <inheritdoc />
public partial class _20261224230614_LastCompletedAppointementDateToClient : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "LastCompletedAppointementDate",
            table: "ClientTable",
            type: "timestamp with time zone",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "LastCompletedAppointementDate",
            table: "ClientTable");
    }
}
