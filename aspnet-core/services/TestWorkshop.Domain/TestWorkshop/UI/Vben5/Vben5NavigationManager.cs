using System;

namespace TestWorkshop;

public class Vben5NavigationManager : IVben5NavigationManager, ISingletonDependency
{
    public Vben5NavigationManager()
    {

    }

    public virtual Task<IReadOnlyCollection<ApplicationMenu>> GetAll()
    {
        var navigations = new List<ApplicationMenu>();

        var navigationDefineitions = new List<NavigationDefinition>();

        navigationDefineitions.AddRange(GetVbenBusiness());
        navigationDefineitions.AddRange(GetDashboard());
        navigationDefineitions.AddRange(GetModules());
        navigationDefineitions.AddRange(GetSystem());

        foreach (var navigationDefineition in navigationDefineitions)
        {
            navigations.Add(navigationDefineition.Menu);
        }

        IReadOnlyCollection<ApplicationMenu> menus = navigations.OrderBy(item => item.Order).ToImmutableList();

        return Task.FromResult(menus);
    }

    private static NavigationDefinition[] GetVbenBusiness()
    {
        var business = new ApplicationMenu(
            name: "Vben5Business",
            displayName: "业务管理",
            url: "/business",
            component: "",
            description: "业务管理",
            icon: "arcticons:activity-manager",
            order: 1)
            .SetProperty("title", "page.business.title");
        business.AddItem(
          new ApplicationMenu(
              name: "Vben5BusinessWorkshopOrders",
              displayName: "订单管理",
              url: "/business/workshoporders",
              component: "/business/workshoporders/index",
              icon: "lucide:clipboard-list",
              order: 1,
              description: "订单管理")
            .SetProperty("title", "page.business.workshoporders"));
        business.AddItem(
          new ApplicationMenu(
              name: "Vben5BusinessAlarms",
              displayName: "报警管理",
              url: "/business/alarms",
              component: "/business/alarms/index",
              icon: "lucide:bell-ring",
              order: 2,
              description: "报警管理")
            .SetProperty("title", "page.business.alarms"));
        business.AddItem(
          new ApplicationMenu(
              name: "Vben5BusinessMyMessage",
              displayName: "我的消息",
              url: "/business/notifications/my-message",
              component: "/business/notifications/my-message/index",
              icon: "lucide:mail-open",
              order: 3,
              description: "我的消息")
            .SetProperty("title", "page.business.notifications.message"));
        business.AddItem(
          new ApplicationMenu(
              name: "Vben5BusinessWorkDevices",
              displayName: "车间设备",
              url: "/business/workshopdevices",
              component: "/business/workshopdevices/index",
              icon: "mdi:factory",
              order: 4,
              description: "车间设备")
            .SetProperty("title", "page.business.workshopdevices"));
        business.AddItem(
          new ApplicationMenu(
              name: "Vben5BusinessMyBroadcast",
              displayName: "我的通告",
              url: "/business/notifications/my-broadcast",
              component: "/business/notifications/my-broadcast/index",
              icon: "lucide:megaphone",
              order: 5,
              description: "我的通告")
            .SetProperty("title", "page.business.notifications.broadcast"));
        return
        [
            new NavigationDefinition(business),
        ];
    }

    private static NavigationDefinition[] GetDashboard()
    {
        var dashboard = new ApplicationMenu(
            name: "Vben5Dashboard",
            displayName: "仪表盘",
            url: "/dashboard",
            component: "",
            description: "仪表盘",
            icon: "lucide:layout-dashboard",
            order: -1)
            .SetProperty("title", "page.dashboard.title");

        dashboard.AddItem(
            new ApplicationMenu(
                name: "Vben5Analysis",
                displayName: "实时监控",
                url: "/analytics",
                component: "/dashboard/analytics/index",
                icon: "lucide:activity",
                order: 0,
                description: "实时监控")
            .SetProperty("affixTab", "true")
            .SetProperty("title", "page.dashboard.analytics")
         );

        dashboard.AddItem(
           new ApplicationMenu(
               name: "Vben5Workbench",
               displayName: "工作台",
               url: "/workspace",
               component: "/dashboard/workspace/index",
               icon: "carbon:workspace",
               order: 1,
               description: "工作台")
           .SetProperty("affixTab", "false")
           .SetProperty("title", "page.dashboard.workspace")
        );

        var about = new ApplicationMenu(
            name: "VbenAbout",
            displayName: "关于",
            url: "/vben-admin/about",
            component: "/_core/about/index",
            description: "关于",
            order: 9999,
            icon: "lucide:copyright")
            .SetProperty("title", "demos.vben.about");

        var profile = new ApplicationMenu(
            name: "Profile",
            displayName: "个人中心",
            url: "/profile",
            component: "/_core/profile/index",
            description: "个人中心",
            icon: "lucide:user",
            order: 9998)
            .SetProperty("hideInMenu", "true")
            .SetProperty("title", "page.auth.profile");

        return
        [
            new NavigationDefinition(dashboard),
            new NavigationDefinition(about),
            new NavigationDefinition(profile),
        ];
    }

    private static NavigationDefinition[] GetModules()
    {
        var modules = new ApplicationMenu(
            name: "Vben5Modules",
            displayName: "平台管理",
            url: "/modules",
            component: "",
            description: "平台管理",
            icon: "ep:platform",
            order: 2)
            .SetProperty("title", "abp.modules.title");
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesWorkshopTelemetry",
              displayName: "图谱文件",
              url: "/modules/platform/telemetry",
              component: "/modules/platform/telemetry/index",
              icon: "mdi:file-cloud",
              order: 1,
              description: "图谱文件")
            .SetProperty("title", "TestWorkshop.Telemetry:Title"));
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesPlatformThresholds",
              displayName: "阈值管理",
              url: "/modules/platform/thresholds",
              component: "/modules/platform/thresholds/index",
              icon: "lucide:sliders-horizontal",
              order: 2,
              description: "阈值管理")
            .SetProperty("title", "page.business.thresholds"));
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesPlatformFiles",
              displayName: "文件管理",
              url: "/modules/platform/files",
              component: "/modules/platform/files/index",
              icon: "mdi-light:file",
              order: 3,
              description: "文件管理")
            .SetProperty("title", "abp.modules.platform.files"));
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesPlatformMessage",
              displayName: "消息管理",
              url: "/modules/platform/notifications/message",
              component: "/modules/platform/notifications/message/index",
              icon: "lucide:mail-open",
              order: 4,
              description: "消息管理")
            .SetProperty("title", "abp.modules.platform.notifications.message"));
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesPlatformBroadcast",
              displayName: "通告管理",
              url: "/modules/platform/notifications/broadcast",
              component: "/modules/platform/notifications/broadcast/index",
              icon: "lucide:megaphone",
              order: 5,
              description: "通告管理")
            .SetProperty("title", "abp.modules.platform.notifications.broadcast"));
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesPlatformMenus",
              displayName: "菜单管理",
              url: "/modules/platform/menus",
              component: "/modules/platform/menus/index",
              icon: "material-symbols-light:menu",
              order: 6,
              description: "菜单管理")
            .SetProperty("title", "abp.modules.platform.menus"));
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesPlatformLayouts",
              displayName: "布局管理",
              url: "/modules/platform/layouts",
              component: "/modules/platform/layouts/index",
              icon: "material-symbols-light:responsive-layout",
              order: 7,
              description: "布局管理")
            .SetProperty("title", "abp.modules.platform.layouts"));
        modules.AddItem(
          new ApplicationMenu(
              name: "Vben5ModulesPlatformDataDictionaries",
              displayName: "数据字典",
              url: "/modules/platform/data-dictionaries",
              component: "/modules/platform/data-dictionaries/index",
              icon: "material-symbols:dictionary-outline",
              order: 8,
              description: "数据字典")
            .SetProperty("title", "abp.modules.platform.dataDictionaries"));

        return
        [
            new NavigationDefinition(modules),
        ];
    }

    private static NavigationDefinition[] GetSystem()
    {
        var system = new ApplicationMenu(
            name: "Vben5System",
            displayName: "系统管理",
            url: "/system",
            component: "",
            description: "系统管理",
            icon: "arcticons:activity-manager",
            order: 3,
            multiTenancySides: MultiTenancySides.Host)
            .SetProperty("title", "abp.system.title");

        system.AddItem(
          new ApplicationMenu(
              name: "Vben5SystemTenants",
              displayName: "租户管理",
              url: "/system/tenants",
              component: "/system/tenants/index",
              icon: "arcticons:tenantcloud-pro",
              order: 1,
              description: "租户管理",
              multiTenancySides: MultiTenancySides.Host)
            .SetProperty("title", "abp.system.tenants"));

        system.AddItem(
          new ApplicationMenu(
              name: "Vben5SystemSecurityLogs",
              displayName: "安全日志",
              url: "/system/identity/securitylogs",
              component: "/system/identity/securitylogs/index",
              icon: "carbon:security",
              order: 2,
              description: "安全日志",
              multiTenancySides: MultiTenancySides.Host)
            .SetProperty("title", "abp.system.securitylogs"));

        system.AddItem(new ApplicationMenu(
               name: "Vben5SystemAuditLogs",
               displayName: "审计日志",
               url: "/system/identity/auditlogs",
               component: "/system/identity/auditlogs/index",
               icon: "fluent-mdl2:compliance-audit",
               order: 3,
               description: "审计日志")
            .SetProperty("title", "abp.system.auditlogs"));

        system.AddItem(
          new ApplicationMenu(
              name: "Vben5SystemUsers",
              displayName: "用户管理",
              url: "/system/identity/users",
              component: "/system/identity/users/index",
              icon: "mdi:user-outline",
              order: 4,
              description: "用户管理")
          .SetProperty("title", "abp.system.identity.users"));
        system.AddItem(
          new ApplicationMenu(
              name: "Vben5SystemRoles",
              displayName: "角色管理",
              url: "/system/identity/roles",
              component: "/system/identity/roles/index",
              icon: "carbon:user-role",
              order: 5,
              description: "角色管理")
          .SetProperty("title", "abp.system.identity.roles"));
        system.AddItem(
          new ApplicationMenu(
              name: "Vben5SystemOrganizationUnits",
              displayName: "组织机构",
              url: "/system/identity/organization-units",
              component: "/system/identity/organization-units/index",
              icon: "clarity:organization-line",
              order: 6,
              description: "组织机构")
          .SetProperty("title", "abp.system.identity.organizationUnits"));

        return
        [
            new NavigationDefinition(system),
        ];
    }


}
