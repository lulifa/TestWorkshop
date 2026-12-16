using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TestWorkshop.Migrations
{
    /// <inheritdoc />
    public partial class RenameSeedUsersToDisplayLabels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE "AbpUsers"
                SET "Name" = CASE "UserName"
                    WHEN 'admin' THEN '系统管理员'
                    WHEN 'project.supervisor' THEN '项目主管01'
                    WHEN 'dispatcher' THEN '调度员01'
                    WHEN 'auditor' THEN '审核员01'
                    WHEN 'hd.supervisor' THEN '黄岛主管01'
                    WHEN 'hd.regional' THEN '黄岛区域01'
                    WHEN 'hd.tester' THEN '黄岛测试01'
                    WHEN 'nb.supervisor' THEN '宁波主管01'
                    WHEN 'nb.regional' THEN '宁波区域01'
                    WHEN 'nb.tester' THEN '宁波测试01'
                    WHEN 'sz.supervisor' THEN '深圳主管01'
                    WHEN 'sz.regional' THEN '深圳区域01'
                    WHEN 'sz.tester' THEN '深圳测试01'
                END
                WHERE "TenantId" IS NULL
                  AND "IsDeleted" = false
                  AND "UserName" IN (
                      'admin',
                      'project.supervisor',
                      'dispatcher',
                      'auditor',
                      'hd.supervisor',
                      'hd.regional',
                      'hd.tester',
                      'nb.supervisor',
                      'nb.regional',
                      'nb.tester',
                      'sz.supervisor',
                      'sz.regional',
                      'sz.tester'
                  );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE "AbpUsers"
                SET "Name" = CASE "UserName"
                    WHEN 'admin' THEN 'admin'
                    WHEN 'project.supervisor' THEN '单船项目主管'
                    WHEN 'dispatcher' THEN '调度员'
                    WHEN 'auditor' THEN '质量审核员'
                    WHEN 'hd.supervisor' THEN '黄岛车间主管'
                    WHEN 'hd.regional' THEN '黄岛车间大区负责人'
                    WHEN 'hd.tester' THEN '黄岛车间测试工程师'
                    WHEN 'nb.supervisor' THEN '宁波车间主管'
                    WHEN 'nb.regional' THEN '宁波车间大区负责人'
                    WHEN 'nb.tester' THEN '宁波车间测试工程师'
                    WHEN 'sz.supervisor' THEN '深圳车间主管'
                    WHEN 'sz.regional' THEN '深圳车间大区负责人'
                    WHEN 'sz.tester' THEN '深圳车间测试工程师'
                END
                WHERE "TenantId" IS NULL
                  AND "IsDeleted" = false
                  AND "UserName" IN (
                      'admin',
                      'project.supervisor',
                      'dispatcher',
                      'auditor',
                      'hd.supervisor',
                      'hd.regional',
                      'hd.tester',
                      'nb.supervisor',
                      'nb.regional',
                      'nb.tester',
                      'sz.supervisor',
                      'sz.regional',
                      'sz.tester'
                  );
                """);
        }
    }
}
