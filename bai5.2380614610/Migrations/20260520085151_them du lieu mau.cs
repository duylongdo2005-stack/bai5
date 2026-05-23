using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace bai5._2380614610.Migrations
{
    /// <inheritdoc />
    public partial class themdulieumau2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // =========================
            // Thêm dữ liệu bảng Grade(s)
            // =========================
            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[]
                {
                    "GradeId",
                    "GradeName"
                },
                values: new object[,]
                {
                    { 1, "Công nghệ thông tin 1" },
                    { 2, "Công nghệ thông tin 2" },
                    { 3, "Kỹ thuật phần mềm" }
                });

            // =========================
            // Thêm dữ liệu bảng Student(s)
            // =========================
            migrationBuilder.InsertData(
                table: "Students",
                columns: new[]
                {
                    "StudentId",
                    "FirstName",
                    "LastName",
                    "GradeId"
                },
                values: new object[,]
                {
                    { 1, "Nguyen", "Van A", 1 },
                    { 2, "Tran", "Thi B", 1 },
                    { 3, "Le", "Van C", 2 },
                    { 4, "Pham", "Minh D", 2 },
                    { 5, "Hoang", "Gia Huy", 3 },
                    { 6, "Vo", "Thanh Long", 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // =========================
            // Xóa dữ liệu bảng Student(s)
            // =========================
            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StudentId",
                keyValue: 6);

            // =========================
            // Xóa dữ liệu bảng Grade(s)
            // =========================
            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "GradeId",
                keyValue: 3);
        }
    }
}