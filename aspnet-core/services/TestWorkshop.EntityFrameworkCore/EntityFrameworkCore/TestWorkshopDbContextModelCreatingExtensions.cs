namespace TestWorkshop.EntityFrameworkCore;

public static class TestWorkshopDbContextModelCreatingExtensions
{

    public static void ConfigureTestWorkshop(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.ConfigureBusiness();

        builder.ConfigurePlatform();

        // 默认先注释掉这个 迁移平台功能，后续在打开这个 注册timescale相关迁移及readme里边的操作
        builder.ConfigureTimeScale();

    }

    public static void ConfigureBusiness(this ModelBuilder builder)
    {
        builder.Entity<WorkshopDevice>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopDevices", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.Code)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .IsRequired();
            b.Property(p => p.Name)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .IsRequired();
            b.ConfigureByConvention();

            b.HasIndex(x => new { x.TenantId, x.Code }).IsUnique();
        });

        builder.Entity<WorkshopOrder>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopOrders", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.OrderNo)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .IsRequired()
                .HasComment("订单号");

            b.Property(p => p.DeviceId)
                .IsRequired()
                .HasComment("关联设备");

            b.Property(p => p.Status)
                .IsRequired()
                .HasComment("测试状态 (0=已录入未测试 1=测试中 2=测试完成未审核 3=已取消 4=审核通过 5=审核不通过)");

            b.Property(p => p.TestStartedAt)
                .HasColumnType("timestamp without time zone")
                .HasComment("实际测试开始时间（本地时间）");

            b.Property(p => p.TestedByUserId)
                .HasComment("实际执行测试的用户ID");

            b.Property(p => p.TestEndedAt)
                .HasColumnType("timestamp without time zone")
                .HasComment("实际测试结束时间（本地时间）");

            b.Property(p => p.ProjectSupervisorUserId)
                .IsRequired()
                .HasComment("单船项目主管用户ID");

            b.Property(p => p.RequiredCompletionTime)
                .HasColumnType("timestamp without time zone")
                .IsRequired()
                .HasComment("要求车间完成测试时间");

            b.Property(p => p.TestReportStatus)
                .IsRequired()
                .HasDefaultValue(WorkshopTestReportStatus.NotReady)
                .HasComment("测试报告获取状态 (0=未获取 1=获取中 2=已就绪 3=获取失败)");

            b.Property(p => p.TestReportFetchedAt)
                .HasColumnType("timestamp without time zone")
                .HasComment("测试报告获取完成时间");

            b.Property(p => p.TenantId)
                .HasComment("租户ID");

            b.ConfigureByConvention();

            b.HasOne<WorkshopDevice>()
                .WithMany()
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.OrderNo)
                .IsUnique()
                .HasFilter("\"TenantId\" IS NULL");
            b.HasIndex(x => new { x.TenantId, x.OrderNo })
                .IsUnique()
                .HasFilter("\"TenantId\" IS NOT NULL");
            b.HasIndex(x => new { x.DeviceId, x.CreationTime })
                .HasDatabaseName("IX_AppWorkshopOrders_DeviceId_CreationTime");
            b.HasIndex(x => new { x.Status, x.TestStartedAt });
            b.HasIndex(x => new { x.Status, x.TestReportStatus });

            // PostgreSQL 部分唯一索引：一个设备只能有一个测试中订单。
            b.HasIndex(x => x.DeviceId)
                .IsUnique()
                .HasFilter("\"Status\" = 1")
                .HasDatabaseName("UX_AppWorkshopOrders_DeviceId_Testing");
        });

        builder.Entity<WorkshopOrderAuditRecord>(b =>
        {
            b.ToTable(
                TestWorkshopDbProperties.DbTablePrefix + "WorkshopOrderAuditRecords",
                TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.OrderId)
                .IsRequired()
                .HasComment("订单ID");

            b.Property(p => p.Result)
                .IsRequired()
                .HasComment("审核结果 (0=不通过 1=通过)");

            b.Property(p => p.MaintenanceSuggestion)
                .HasMaxLength(TestWorkshopConsts.MaxLength2000)
                .HasComment("维保建议");

            b.Property(p => p.AuditorUserId)
                .IsRequired()
                .HasComment("审核人用户ID");

            b.Property(p => p.AuditorName)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .IsRequired()
                .HasComment("审核人姓名");

            b.Property(p => p.AuditedAt)
                .HasColumnType("timestamp without time zone")
                .IsRequired()
                .HasComment("审核时间");

            b.Property(p => p.ReportFileCount)
                .IsRequired()
                .HasDefaultValue(0)
                .HasComment("审核时的报告文件数量");

            b.Property(p => p.TenantId)
                .HasComment("租户ID");

            b.ConfigureByConvention();

            b.HasOne<WorkshopOrder>()
                .WithMany()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => new { x.OrderId, x.AuditedAt });
        });

        builder.Entity<WorkshopOrderReportFetchRecord>(b =>
        {
            b.ToTable(
                TestWorkshopDbProperties.DbTablePrefix + "WorkshopOrderReportFetchRecords",
                TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.OrderId)
                .IsRequired()
                .HasComment("订单ID");
            b.Property(p => p.TriggerType)
                .IsRequired()
                .HasComment("触发方式 (0=自动 1=手动)");
            b.Property(p => p.Status)
                .IsRequired()
                .HasComment("请求状态 (0=排队中 1=获取中 2=无报告 3=成功 4=失败)");
            b.Property(p => p.AttemptNo)
                .IsRequired()
                .HasComment("请求序号");
            b.Property(p => p.ScheduledAt)
                .HasColumnType("timestamp without time zone")
                .IsRequired()
                .HasComment("允许执行本次请求的时间");
            b.Property(p => p.StartedAt)
                .HasColumnType("timestamp without time zone")
                .HasComment("开始请求时间");
            b.Property(p => p.CompletedAt)
                .HasColumnType("timestamp without time zone")
                .HasComment("请求完成时间");
            b.Property(p => p.HttpStatusCode)
                .HasComment("外部接口HTTP状态码");
            b.Property(p => p.ExternalReportId)
                .HasMaxLength(TestWorkshopConsts.MaxLength256)
                .HasComment("外部报告ID（接口确定后使用）");
            b.Property(p => p.ErrorCode)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasComment("错误码");
            b.Property(p => p.ErrorMessage)
                .HasMaxLength(TestWorkshopConsts.MaxLength2000)
                .HasComment("错误信息");
            b.Property(p => p.FileCount)
                .IsRequired()
                .HasComment("本次获取的文件数量");
            b.Property(p => p.IsRetryable)
                .IsRequired()
                .HasDefaultValue(true)
                .HasComment("失败后是否允许自动重试");
            b.Property(p => p.TenantId)
                .HasComment("租户ID");

            b.ConfigureByConvention();

            b.HasOne<WorkshopOrder>()
                .WithMany()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => new { x.OrderId, x.CreationTime })
                .HasDatabaseName("IX_AppWorkshopOrderReportFetchRecords_OrderId_CreationTime");
            b.HasIndex(x => new { x.Status, x.ScheduledAt })
                .HasDatabaseName("IX_AppWorkshopOrderReportFetchRecords_Status_ScheduledAt");
            b.HasIndex(x => x.OrderId)
                .IsUnique()
                .HasFilter("\"Status\" IN (0, 1) AND \"IsDeleted\" = false")
                .HasDatabaseName("UX_AppWorkshopOrderReportFetchRecords_ActiveOrder");
        });

        // ✅ WorkshopTelemetryTask 配置（清爽版）
        builder.Entity<WorkshopTelemetryTask>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopTelemetryTasks", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            // 关联 FileObject 的外键
            b.Property(p => p.FileObjectId)
                .IsRequired()
                .HasComment("关联的 FileObject ID");

            b.Property(p => p.OrderId)
                .HasComment("关联订单ID，历史数据可能为空");

            b.Property(p => p.ReplacedByTaskId)
                .HasComment("被哪个任务替换");

            // 业务状态
            b.Property(p => p.Status)
                .IsRequired()
                .HasComment("处理状态 (0=Pending 1=Processing 2=Success 3=Failed)");

            b.Property(p => p.RetryCount)
                .IsRequired()
                .HasDefaultValue(0)
                .HasComment("重试次数");

            b.Property(p => p.NextRetryTime)
                .HasColumnType("timestamp with time zone")
                .HasComment("下次重试时间");

            b.Property(p => p.Error)
                .HasMaxLength(2000)
                .HasComment("错误信息");

            b.Property(p => p.RecordCount)
                .HasComment("解析的记录数");

            // 时间字段
            b.Property(p => p.CreatedAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired()
                .HasComment("创建时间");

            b.Property(p => p.ProcessedAt)
                .HasColumnType("timestamp with time zone")
                .HasComment("处理完成时间");

            b.Property(p => p.ProcessingStartedAt)
                .HasColumnType("timestamp with time zone")
                .HasComment("任务开始处理的时间，用于判断是否卡死");

            b.Property(p => p.ExpiresAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired()
                .HasComment("过期时间");

            // 多租户
            b.Property(p => p.TenantId)
                .HasComment("租户ID");

            b.ConfigureByConvention();

            b.HasOne<WorkshopOrder>()
                .WithMany()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(x => x.FileObjectId);

            b.HasIndex(x => x.OrderId);

            b.HasIndex(x => x.ReplacedByTaskId);

            b.HasIndex(x => new { x.Status, x.CreatedAt });

            b.HasIndex(x => new { x.ExpiresAt, x.Status });

            b.HasIndex(x => x.CreatedAt);

        });

        builder.Entity<WorkshopDeviceHeartbeat>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopDeviceHeartbeats", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.DeviceId)
                .IsRequired()
                .HasComment("关联设备ID");

            b.Property(p => p.DeviceCode)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .IsRequired()
                .HasComment("设备编码（下位机上报）");

            b.Property(p => p.LastHeartbeatAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired()
                .HasComment("最近一次心跳时间");

            b.Property(p => p.FirstHeartbeatAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired()
                .HasComment("第一次心跳时间");

            b.Property(p => p.TotalRuntimeSeconds)
                .IsRequired()
                .HasDefaultValue(0L)
                .HasComment("累计运行秒数");

            b.ConfigureByConvention();

            b.HasOne<WorkshopDevice>()
                .WithMany()
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => x.DeviceCode)
                .IsUnique();
        });

        builder.Entity<WorkshopThresholdRule>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopThresholdRules", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.DeviceType)
                .IsRequired()
                .HasComment("设备类型 (1=FIVA 2=PUMP 3=ICU 4=SENSOR)");

            b.Property(p => p.DataItemType)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .IsRequired()
                .HasComment("数据类型/物理量编码");

            b.Property(p => p.UpperLimit)
                .HasColumnType("numeric(18,4)")
                .HasComment("上限阈值，超过视为偏高");

            b.Property(p => p.LowerLimit)
                .HasColumnType("numeric(18,4)")
                .HasComment("下限阈值，低于视为偏低");

            b.Property(p => p.AlarmContent)
                .HasMaxLength(256)
                .HasComment("报警内容");

            b.Property(p => p.Enabled)
                .IsRequired()
                .HasDefaultValue(true)
                .HasComment("是否启用");

            b.ConfigureByConvention();

            // 同一设备类型下，每个数据类型最多一条规则。
            // 规则是软删除，这里必须只对未删除的行做唯一约束，否则删除后重新配置会冲突。
            b.HasIndex(x => new { x.DeviceType, x.DataItemType })
                .IsUnique()
                .HasFilter("\"IsDeleted\" = false");
        });

        builder.Entity<WorkshopAlarm>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopAlarms", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.AlarmType)
                .IsRequired()
                .HasComment("报警类型 (1=阈值 2=关联 3=设备 4=通信)");

            b.Property(p => p.DeviceId)
                .IsRequired()
                .HasComment("测试台设备ID");

            b.Property(p => p.DeviceCode)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .IsRequired()
                .HasComment("测试台设备编码");

            b.Property(p => p.OrganizationUnitId)
                .IsRequired()
                .HasComment("所属车间，报警可见性按此过滤");

            b.Property(p => p.DataItemType)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .IsRequired()
                .HasComment("数据类型/物理量编码，空字符串表示不区分");

            b.Property(p => p.Content)
                .HasMaxLength(256)
                .HasComment("报警内容");

            b.Property(p => p.StartedAt)
                .HasColumnType("timestamp with time zone")
                .IsRequired()
                .HasComment("报警成立时间");

            b.Property(p => p.Status)
                .IsRequired()
                .HasComment("状态 (1=进行中 2=已恢复)");

            b.Property(p => p.ClearedAt)
                .HasColumnType("timestamp with time zone")
                .HasComment("恢复时间");

            b.ConfigureByConvention();

            // 同一条报警（类型 + 测试台 + 数据类型）同时只允许一条进行中的记录
            b.HasIndex(x => new { x.AlarmType, x.DeviceId, x.DataItemType })
                .IsUnique()
                .HasFilter("\"Status\" = 1 AND \"IsDeleted\" = false")
                .HasDatabaseName("UX_AppWorkshopAlarms_Active");

            // 列表页：按车间 + 状态 + 时间查询
            b.HasIndex(x => new { x.OrganizationUnitId, x.Status, x.StartedAt });

            // 保留清理：按状态和恢复时间批量删除历史报警
            b.HasIndex(x => new { x.Status, x.ClearedAt })
                .HasDatabaseName("IX_AppWorkshopAlarms_Status_ClearedAt");
        });
    }

    public static void ConfigureTimeScale(this ModelBuilder builder)
    {
        builder.Entity<WorkshopDeviceTelemetry>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopDeviceTelemetries", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => new { x.DeviceId, x.Timestamp, x.ChannelType });

            b.Property(p => p.ChannelType)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .IsRequired();
            b.Property(p => p.Timestamp).HasColumnType("timestamp with time zone").IsRequired();
            b.Property(p => p.StartTime).HasColumnType("timestamp without time zone");
            b.Property(p => p.EndTime).HasColumnType("timestamp without time zone");
            b.Property(p => p.StartTime2).HasColumnType("timestamp without time zone");
            b.Property(p => p.EndTime2).HasColumnType("timestamp without time zone");
            b.Property(p => p.TestDate).HasColumnType("timestamp without time zone");
            b.Property(p => p.DeviceId).IsRequired();
            b.Property(p => p.TaskId).IsRequired();
            b.Property(p => p.Value).IsRequired();
            b.Property(p => p.Value).HasColumnType("double precision[]");

            b.Property(p => p.TestedDeviceCode).HasMaxLength(TestWorkshopConsts.MaxLength64);
            b.Property(p => p.TestedDeviceName).HasMaxLength(TestWorkshopConsts.MaxLength128);
            b.Property(p => p.PilotSN).HasMaxLength(TestWorkshopConsts.MaxLength64);
            b.Property(p => p.ShipName).HasMaxLength(TestWorkshopConsts.MaxLength128);
            b.Property(p => p.TestBy).HasMaxLength(TestWorkshopConsts.MaxLength64);

            b.ConfigureByConvention();

            b.HasIndex(x => new { x.TaskId, x.Timestamp });
        });

        builder.Entity<WorkshopRealtimeData>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "WorkshopRealtimeData", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => new { x.DeviceId, x.Timestamp });

            b.Property(p => p.Timestamp).HasColumnType("timestamp with time zone").IsRequired();
            b.Property(p => p.DeviceCode)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .IsRequired();

            b.Property(p => p.Pressure).HasColumnType("numeric(18,4)");
            b.Property(p => p.Flow).HasColumnType("numeric(18,4)");
            b.Property(p => p.Temperature).HasColumnType("numeric(18,4)");
            b.Property(p => p.Torque).HasColumnType("numeric(18,4)");
            b.Property(p => p.Vibration).HasColumnType("numeric(18,4)");
            b.Property(p => p.EmergencyStop);
            b.Property(p => p.ReceivedAt).HasColumnType("timestamp with time zone").IsRequired();

            b.ConfigureByConvention();
        });
    }

    public static void ConfigurePlatform(this ModelBuilder builder)
    {
        builder.Entity<FileObject>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "FileObjects", TestWorkshopDbProperties.DbSchema);

            b.HasKey(x => x.Id);

            b.Property(p => p.BlobPath)
                .HasMaxLength(TestWorkshopConsts.MaxLength1024)
                .IsRequired();
            b.Property(p => p.FileName)
                .HasMaxLength(TestWorkshopConsts.MaxLength256)
                .IsRequired();
            b.Property(p => p.ContentType)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .IsRequired();
            b.Property(p => p.OwnerType)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .IsRequired();
            b.Property(p => p.OwnerId)
                .HasMaxLength(TestWorkshopConsts.MaxLength128);

            b.Property(p => p.ExtraProperties)
                .HasColumnType("text")
                .IsRequired();

            b.ConfigureByConvention();

            b.HasIndex(x => new { x.OwnerType, x.OwnerId });
            b.HasIndex(x => x.CreationTime);
        });

        builder.Entity<Layout>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "Layouts", TestWorkshopDbProperties.DbSchema);

            b.Property(p => p.Framework)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasColumnName(nameof(Layout.Framework))
                .IsRequired();

            b.ConfigureRoute();
        });

        builder.Entity<Menu>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "Menus", TestWorkshopDbProperties.DbSchema);

            b.ConfigureRoute();

            b.Property(p => p.Framework)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasColumnName(nameof(Menu.Framework))
                .IsRequired();
            b.Property(p => p.Component)
                .HasMaxLength(TestWorkshopConsts.MaxLength256)
                .HasColumnName(nameof(Menu.Component))
                .IsRequired();
            b.Property(p => p.Code)
                .HasMaxLength(TestWorkshopConsts.MaxCodeLength)
                .HasColumnName(nameof(Menu.Code))
                .IsRequired();
        });

        builder.Entity<RoleMenu>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "RoleMenus", TestWorkshopDbProperties.DbSchema);

            b.Property(p => p.RoleName)
                .IsRequired()
                .HasMaxLength(TestWorkshopConsts.MaxLength256)
                .HasColumnName(nameof(RoleMenu.RoleName));

            b.ConfigureByConvention();

            b.HasIndex(i => new { i.RoleName, i.MenuId });
        });

        builder.Entity<UserMenu>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "UserMenus", TestWorkshopDbProperties.DbSchema);

            b.ConfigureByConvention();

            b.HasIndex(i => new { i.UserId, i.MenuId });
        });

        builder.Entity<UserFavoriteMenu>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "UserFavoriteMenus", TestWorkshopDbProperties.DbSchema);

            b.Property(p => p.Framework)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasColumnName(nameof(Menu.Framework))
                .IsRequired();
            b.Property(p => p.DisplayName)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .HasColumnName(nameof(Route.DisplayName))
                .IsRequired();
            b.Property(p => p.Name)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasColumnName(nameof(Route.Name))
                .IsRequired();
            b.Property(p => p.Path)
                .HasMaxLength(TestWorkshopConsts.MaxLength256)
                .HasColumnName(nameof(Route.Path))
                .IsRequired();

            b.Property(p => p.Icon)
                .HasMaxLength(TestWorkshopConsts.MaxLength512)
                .HasColumnName(nameof(UserFavoriteMenu.Icon));
            b.Property(p => p.Color)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasColumnName(nameof(UserFavoriteMenu.Color));
            b.Property(p => p.AliasName)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .HasColumnName(nameof(UserFavoriteMenu.AliasName));

            b.ConfigureByConvention();

            b.HasIndex(i => new { i.UserId, i.MenuId });
        });

        builder.Entity<Data>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "Datas", TestWorkshopDbProperties.DbSchema);

            b.Property(p => p.Code)
                .HasMaxLength(TestWorkshopConsts.MaxLength1024)
                .HasColumnName(nameof(Data.Code))
                .IsRequired();
            b.Property(p => p.Name)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasColumnName(nameof(Data.Name))
                .IsRequired();
            b.Property(p => p.DisplayName)
               .HasMaxLength(TestWorkshopConsts.MaxLength128)
               .HasColumnName(nameof(Data.DisplayName))
               .IsRequired();
            b.Property(p => p.Description)
                .HasMaxLength(TestWorkshopConsts.MaxLength1024)
                .HasColumnName(nameof(Data.Description));

            b.ConfigureByConvention();

            b.HasMany(p => p.Items)
                .WithOne()
                .HasForeignKey(fk => fk.DataId)
                .IsRequired();

            b.HasIndex(i => new { i.Name });
        });

        builder.Entity<DataItem>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "DataItems", TestWorkshopDbProperties.DbSchema);

            b.Property(p => p.DefaultValue)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .HasColumnName(nameof(DataItem.DefaultValue));
            b.Property(p => p.Name)
                .HasMaxLength(TestWorkshopConsts.MaxLength64)
                .HasColumnName(nameof(DataItem.Name))
                .IsRequired();
            b.Property(p => p.DisplayName)
               .HasMaxLength(TestWorkshopConsts.MaxLength128)
               .HasColumnName(nameof(DataItem.DisplayName))
               .IsRequired();
            b.Property(p => p.Description)
                .HasMaxLength(TestWorkshopConsts.MaxLength1024)
                .HasColumnName(nameof(DataItem.Description));

            b.Property(p => p.AllowBeNull).HasDefaultValue(true);

            b.ConfigureByConvention();

            b.HasIndex(i => new { i.Name });
        });

        builder.Entity<Notification>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "Notifications", TestWorkshopDbProperties.DbSchema);

            // 租户id
            b.Property(e => e.TenantId)
                .HasComment("租户id");

            // 消息标题 - 必填，最大长度128
            b.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .HasComment("消息标题");

            // 消息内容 - 必填，最大长度1024
            b.Property(e => e.Content)
                .IsRequired()
                .HasMaxLength(TestWorkshopConsts.MaxLength1024)
                .HasComment("消息内容");

            // 消息类型
            b.Property(e => e.MessageType)
                .HasComment("消息类型");

            // 消息等级
            b.Property(e => e.MessageLevel)
                .HasComment("消息等级");

            // 发送人用户Id - 必填
            b.Property(e => e.SenderUserId)
                .HasComment("发送人用户Id");

            // 发送人用户名 - 必填，最大长度128
            b.Property(e => e.SenderUserName)
                .IsRequired()
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .HasComment("发送人用户名");

            // 接收人用户Id
            b.Property(e => e.ReceiveUserId)
                .HasComment("接收人用户Id");

            // 接收人用户名 - 最大长度128
            b.Property(e => e.ReceiveUserName)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .HasComment("接收人用户名");

            // 是否已读 - 必填
            b.Property(e => e.Read)
                .IsRequired()
                .HasComment("是否已读");

            // 已读时间
            b.Property(e => e.ReadTime)
                .HasComment("已读时间");

            b.ConfigureByConvention();

        });

        builder.Entity<NotificationSubscription>(b =>
        {
            b.ToTable(TestWorkshopDbProperties.DbTablePrefix + "NotificationSubscriptions", TestWorkshopDbProperties.DbSchema);

            // 租户id
            b.Property(e => e.TenantId)
                .HasComment("租户id");

            // 消息Id - 必填
            b.Property(e => e.NotificationId)
                .IsRequired()
                .HasComment("消息Id");

            // 接收人用户Id - 必填
            b.Property(e => e.ReceiveUserId)
                .IsRequired()
                .HasComment("接收人用户Id");

            // 接收人用户名 - 最大长度128
            b.Property(e => e.ReceiveUserName)
                .HasMaxLength(TestWorkshopConsts.MaxLength128)
                .HasComment("接收人用户名");

            // 是否已读 - 必填
            b.Property(e => e.Read)
                .IsRequired()
                .HasComment("是否已读");

            // 已读时间 - 必填
            b.Property(e => e.ReadTime)
                .IsRequired()
                .HasComment("已读时间");

            b.ConfigureByConvention();

            b.HasIndex(e => e.NotificationId);

            b.HasIndex(e => e.ReceiveUserId);

        });

    }

    public static EntityTypeBuilder<TRoute> ConfigureRoute<TRoute>(this EntityTypeBuilder<TRoute> builder)
        where TRoute : Route
    {
        builder
            .Property(p => p.DisplayName)
            .HasMaxLength(TestWorkshopConsts.MaxLength128)
            .HasColumnName(nameof(Route.DisplayName))
            .IsRequired();
        builder
            .Property(p => p.Name)
            .HasMaxLength(TestWorkshopConsts.MaxLength64)
            .HasColumnName(nameof(Route.Name))
            .IsRequired();
        builder
            .Property(p => p.Path)
            .HasMaxLength(TestWorkshopConsts.MaxLength256)
            .HasColumnName(nameof(Route.Path));
        builder
            .Property(p => p.Redirect)
            .HasMaxLength(TestWorkshopConsts.MaxLength256)
            .HasColumnName(nameof(Route.Redirect));

        builder.ConfigureByConvention();

        return builder;
    }

}
