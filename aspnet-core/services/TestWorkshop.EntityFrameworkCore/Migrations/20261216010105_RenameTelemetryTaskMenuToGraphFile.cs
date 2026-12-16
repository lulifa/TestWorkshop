using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestWorkshop.Migrations
{
    /// <inheritdoc />
    public partial class RenameTelemetryTaskMenuToGraphFile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE "AppMenus"
                SET "DisplayName" = '图谱文件',
                    "Description" = '图谱文件'
                WHERE "Name" = 'Vben5ModulesWorkshopTelemetry'
                  AND "IsDeleted" = false;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE "AppMenus"
                SET "DisplayName" = '遥测任务',
                    "Description" = '遥测任务'
                WHERE "Name" = 'Vben5ModulesWorkshopTelemetry'
                  AND "IsDeleted" = false;
                """);
        }
    }
}
