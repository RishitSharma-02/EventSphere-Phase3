using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CoreOperations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ReminderBookingId",
                table: "Notifications",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RequestId",
                table: "Bookings",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Settings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ReminderLeadHours = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Settings", x => x.Id);
                    table.CheckConstraint("CK_Settings_Singleton", "[Id] = 1 AND [ReminderLeadHours] BETWEEN 1 AND 168");
                });

            migrationBuilder.InsertData(
                table: "Settings",
                columns: new[] { "Id", "ReminderLeadHours" },
                values: new object[] { 1, 24 });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ReminderBookingId",
                table: "Notifications",
                column: "ReminderBookingId",
                unique: true,
                filter: "[ReminderBookingId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EventId_ParticipantId_RequestId",
                table: "Bookings",
                columns: new[] { "EventId", "ParticipantId", "RequestId" },
                unique: true,
                filter: "[RequestId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Bookings_ReminderBookingId",
                table: "Notifications",
                column: "ReminderBookingId",
                principalTable: "Bookings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Bookings_ReminderBookingId",
                table: "Notifications");

            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ReminderBookingId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_EventId_ParticipantId_RequestId",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "ReminderBookingId",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "RequestId",
                table: "Bookings");
        }
    }
}
