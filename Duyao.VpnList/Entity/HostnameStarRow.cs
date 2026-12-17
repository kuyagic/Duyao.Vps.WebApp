namespace Duyao.VpnList.Entity;

/// <summary>
/// left join 查询的标量投影（EF Core 无法在投影中直接返回实体，故拆成标量列）
/// </summary>
public class HostnameStarRow
{
    public long Id { get; set; }
    public string Ip { get; set; } = "";
    public string Port { get; set; } = "";
    public string? HostName { get; set; }
    public string? Country { get; set; }
    public string? AsnOrg { get; set; }
    public string? Ext1 { get; set; }
    public string? Ext2 { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
    public int IsValid { get; set; }
    public int IsStar { get; set; }
    public int IsHostnameStar { get; set; }
}
