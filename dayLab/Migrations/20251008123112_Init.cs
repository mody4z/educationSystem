using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace dayLab.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Manager = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    hours = table.Column<int>(type: "int", nullable: false),
                    degree = table.Column<int>(type: "int", nullable: false),
                    minDegree = table.Column<int>(type: "int", nullable: false),
                    dept_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Courses_Departments_dept_id",
                        column: x => x.dept_id,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "trainees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    img = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    grade = table.Column<int>(type: "int", nullable: false),
                    dept_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trainees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_trainees_Departments_dept_id",
                        column: x => x.dept_id,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "instrucors",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    img = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    salary = table.Column<int>(type: "int", nullable: false),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    dept_id = table.Column<int>(type: "int", nullable: false),
                    crs_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instrucors", x => x.ID);
                    table.ForeignKey(
                        name: "FK_instrucors_Courses_crs_id",
                        column: x => x.crs_id,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_instrucors_Departments_dept_id",
                        column: x => x.dept_id,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateTable(
                name: "crsResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    degree = table.Column<int>(type: "int", nullable: false),
                    TraineeId = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_crsResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_crsResults_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_crsResults_trainees_TraineeId",
                        column: x => x.TraineeId,
                        principalTable: "trainees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Manager", "Name" },
                values: new object[,]
                {
                    { 1, "Ahmed", "C#" },
                    { 2, "Mohamed", "Java" },
                    { 3, "Ali", "Testing" },
                    { 4, "Omar", "DevOps" },
                    { 5, "Salma", "Python" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Name", "degree", "dept_id", "hours", "minDegree" },
                values: new object[,]
                {
                    { 1, "C# Basics", 100, 1, 40, 60 },
                    { 2, "C# Advanced", 100, 1, 60, 60 },
                    { 3, "Java Basics", 100, 2, 40, 60 },
                    { 4, "Java Advanced", 100, 2, 60, 60 },
                    { 5, "Testing Basics", 100, 3, 40, 60 },
                    { 6, "Testing Advanced", 100, 3, 60, 60 },
                    { 7, "DevOps Fundamentals", 100, 4, 50, 60 },
                    { 8, "Python Basics", 100, 5, 40, 60 },
                    { 9, "Python Advanced", 100, 5, 60, 60 }
                });

            migrationBuilder.InsertData(
                table: "trainees",
                columns: new[] { "Id", "Address", "Name", "dept_id", "grade", "img" },
                values: new object[,]
                {
                    { 1, "Cairo", "Trainee1", 1, 90, "t1.jpg" },
                    { 2, "Giza", "Trainee2", 2, 85, "t2.jpg" },
                    { 3, "Alex", "Trainee3", 3, 80, "t3.jpg" },
                    { 4, "Tanta", "Trainee4", 4, 75, "t4.jpg" },
                    { 5, "Mansoura", "Trainee5", 5, 95, "t5.jpg" }
                });

            migrationBuilder.InsertData(
                table: "crsResults",
                columns: new[] { "Id", "CourseId", "TraineeId", "degree" },
                values: new object[,]
                {
                    { 1, 1, 1, 95 },
                    { 2, 3, 2, 85 },
                    { 3, 5, 3, 75 },
                    { 4, 2, 4, 90 },
                    { 5, 4, 5, 80 }
                });

            migrationBuilder.InsertData(
                table: "instrucors",
                columns: new[] { "ID", "Name", "address", "crs_id", "dept_id", "img", "salary" },
                values: new object[,]
                {
                    { 1, "Ahmed", "Cairo", 1, 1, "a.jpg", 1500 },
                    { 2, "Mohamed", "Giza", 3, 2, "b.jpg", 1600 },
                    { 3, "Ali", "Alex", 5, 3, "c.jpg", 1700 },
                    { 4, "Omar", "Tanta", 7, 4, "d.jpg", 1800 },
                    { 5, "Salma", "Mansoura", 9, 5, "e.jpg", 1900 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_dept_id",
                table: "Courses",
                column: "dept_id");

            migrationBuilder.CreateIndex(
                name: "IX_crsResults_CourseId",
                table: "crsResults",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_crsResults_TraineeId",
                table: "crsResults",
                column: "TraineeId");

            migrationBuilder.CreateIndex(
                name: "IX_instrucors_crs_id",
                table: "instrucors",
                column: "crs_id");

            migrationBuilder.CreateIndex(
                name: "IX_instrucors_dept_id",
                table: "instrucors",
                column: "dept_id");

            migrationBuilder.CreateIndex(
                name: "IX_trainees_dept_id",
                table: "trainees",
                column: "dept_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "crsResults");

            migrationBuilder.DropTable(
                name: "instrucors");

            migrationBuilder.DropTable(
                name: "trainees");

            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
