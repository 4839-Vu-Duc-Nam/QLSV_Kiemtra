using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLSV.Migrations
{
    /// <inheritdoc />
    public partial class FixLengthHinh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhViens_NganhHocs_MaNganh",
                table: "SinhViens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SinhViens",
                table: "SinhViens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NganhHocs",
                table: "NganhHocs");

            migrationBuilder.RenameTable(
                name: "SinhViens",
                newName: "SinhVien");

            migrationBuilder.RenameTable(
                name: "NganhHocs",
                newName: "NganhHoc");

            migrationBuilder.RenameIndex(
                name: "IX_SinhViens_MaNganh",
                table: "SinhVien",
                newName: "IX_SinhVien_MaNganh");

            migrationBuilder.AlterColumn<string>(
                name: "Hinh",
                table: "SinhVien",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SinhVien",
                table: "SinhVien",
                column: "MaSV");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NganhHoc",
                table: "NganhHoc",
                column: "MaNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhVien_NganhHoc_MaNganh",
                table: "SinhVien",
                column: "MaNganh",
                principalTable: "NganhHoc",
                principalColumn: "MaNganh",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhVien_NganhHoc_MaNganh",
                table: "SinhVien");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SinhVien",
                table: "SinhVien");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NganhHoc",
                table: "NganhHoc");

            migrationBuilder.RenameTable(
                name: "SinhVien",
                newName: "SinhViens");

            migrationBuilder.RenameTable(
                name: "NganhHoc",
                newName: "NganhHocs");

            migrationBuilder.RenameIndex(
                name: "IX_SinhVien_MaNganh",
                table: "SinhViens",
                newName: "IX_SinhViens_MaNganh");

            migrationBuilder.AlterColumn<string>(
                name: "Hinh",
                table: "SinhViens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SinhViens",
                table: "SinhViens",
                column: "MaSV");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NganhHocs",
                table: "NganhHocs",
                column: "MaNganh");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhViens_NganhHocs_MaNganh",
                table: "SinhViens",
                column: "MaNganh",
                principalTable: "NganhHocs",
                principalColumn: "MaNganh",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
