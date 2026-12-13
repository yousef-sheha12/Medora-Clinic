using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedoraClinic.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueDoctorLocationIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DoctorLocations_DoctorId",
                table: "DoctorLocations");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorLocations_DoctorId_LocationId",
                table: "DoctorLocations",
                columns: new[] { "DoctorId", "LocationId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DoctorLocations_DoctorId_LocationId",
                table: "DoctorLocations");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorLocations_DoctorId",
                table: "DoctorLocations",
                column: "DoctorId");
        }
    }
}
