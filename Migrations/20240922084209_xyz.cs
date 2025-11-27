using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElectronicSignature.Migrations
{
    /// <inheritdoc />
    public partial class xyz : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Users_UploaderUserId",
                table: "Documents");

            migrationBuilder.RenameColumn(
                name: "Start",
                table: "SignaturePlacements",
                newName: "Y");

            migrationBuilder.RenameColumn(
                name: "End",
                table: "SignaturePlacements",
                newName: "X");

            migrationBuilder.RenameColumn(
                name: "UploaderUserId",
                table: "Documents",
                newName: "UploaderId");

            migrationBuilder.RenameIndex(
                name: "IX_Documents_UploaderUserId",
                table: "Documents",
                newName: "IX_Documents_UploaderId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Users_UploaderId",
                table: "Documents",
                column: "UploaderId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Documents_Users_UploaderId",
                table: "Documents");

            migrationBuilder.RenameColumn(
                name: "Y",
                table: "SignaturePlacements",
                newName: "Start");

            migrationBuilder.RenameColumn(
                name: "X",
                table: "SignaturePlacements",
                newName: "End");

            migrationBuilder.RenameColumn(
                name: "UploaderId",
                table: "Documents",
                newName: "UploaderUserId");

            migrationBuilder.RenameIndex(
                name: "IX_Documents_UploaderId",
                table: "Documents",
                newName: "IX_Documents_UploaderUserId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Documents_Users_UploaderUserId",
                table: "Documents",
                column: "UploaderUserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
