using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    Specialty = table.Column<string>(type: "TEXT", nullable: false),
                    ProfileImagePath = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FirstName", "LastName", "ProfileImagePath", "Specialty" },
                values: new object[,]
                {
                    { 1, "Аты1", "Тегі1", null, "Бағдарламалық жасақтама" },
                    { 2, "Аты2", "Тегі2", null, "Ақпараттық жүйелер" },
                    { 3, "Аты3", "Тегі3", null, "Бағдарламалық жасақтама" },
                    { 4, "Аты4", "Тегі4", null, "Ақпараттық жүйелер" },
                    { 5, "Аты5", "Тегі5", null, "Бағдарламалық жасақтама" },
                    { 6, "Аты6", "Тегі6", null, "Ақпараттық жүйелер" },
                    { 7, "Аты7", "Тегі7", null, "Бағдарламалық жасақтама" },
                    { 8, "Аты8", "Тегі8", null, "Ақпараттық жүйелер" },
                    { 9, "Аты9", "Тегі9", null, "Бағдарламалық жасақтама" },
                    { 10, "Аты10", "Тегі10", null, "Ақпараттық жүйелер" },
                    { 11, "Аты11", "Тегі11", null, "Бағдарламалық жасақтама" },
                    { 12, "Аты12", "Тегі12", null, "Ақпараттық жүйелер" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
