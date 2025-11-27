using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectronicSignature.Migrations
{
    /// <inheritdoc />
    public partial class stat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "X",
                table: "SignaturePlacements");

            migrationBuilder.DropColumn(
                name: "Y",
                table: "SignaturePlacements");

            migrationBuilder.AlterColumn<double>(
                name: "Width",
                table: "SignaturePlacements",
                type: "float",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<double>(
                name: "Height",
                table: "SignaturePlacements",
                type: "float",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AddColumn<int>(
                name: "End",
                table: "SignaturePlacements",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Start",
                table: "SignaturePlacements",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "End",
                table: "SignaturePlacements");

            migrationBuilder.DropColumn(
                name: "Start",
                table: "SignaturePlacements");

            migrationBuilder.AlterColumn<float>(
                name: "Width",
                table: "SignaturePlacements",
                type: "real",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<float>(
                name: "Height",
                table: "SignaturePlacements",
                type: "real",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AddColumn<float>(
                name: "X",
                table: "SignaturePlacements",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Y",
                table: "SignaturePlacements",
                type: "real",
                nullable: false,
                defaultValue: 0f);
        }
    }
}
