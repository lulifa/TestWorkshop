namespace TestWorkshop;

public class TenantConnectionStringSetInput
{
    [Required]
    [DynamicStringLength(typeof(TenantConnectionStringConsts), nameof(TenantConnectionStringConsts.MaxNameLength))]
    public string Name { get; set; }

    [Required]
    [DisableAuditing]
    [DynamicStringLength(typeof(TenantConnectionStringConsts), nameof(TenantConnectionStringConsts.MaxValueLength))]
    public string Value { get; set; }

}
