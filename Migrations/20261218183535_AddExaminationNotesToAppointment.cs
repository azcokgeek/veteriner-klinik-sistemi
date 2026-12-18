using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace veteriner_klinik_sistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddExaminationNotesToAppointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ExaminationNotes",
                table: "Appointments",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExaminationNotes",
                table: "Appointments");
        }
    }
}
