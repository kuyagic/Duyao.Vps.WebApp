using Newtonsoft.Json;

namespace Duyao.VpnList.Entity;

/// <summary>
/// 查询返回类：VpnInfo 实体 + 该记录 hostname 是否已收藏（1 已收藏 / 0 未收藏）
/// JSON 中同时包含扁平字段与 vpn_info 实体，保持与原接口返回字段兼容
/// </summary>
public class VpnInfoWithHostnameStar
{
    /// <summary>
    /// 原始 VpnInfo 实体
    /// </summary>
    [JsonIgnore()]
    public VpnInfo VpnInfo { get; set; } = new();

    /// <summary>
    /// hostname 是否在收藏表中：1 已收藏 / 0 未收藏
    /// </summary>
    [JsonProperty("is_hostname_star")]
    public int IsHostnameStar { get; set; }

    [JsonProperty("id")]
    public long Id
    {
        get => VpnInfo.Id;
        set => VpnInfo.Id = value;
    }

    [JsonProperty("ip")]
    public string Ip
    {
        get => VpnInfo.Ip;
        set => VpnInfo.Ip = value;
    }

    [JsonProperty("port")]
    public string Port
    {
        get => VpnInfo.Port;
        set => VpnInfo.Port = value;
    }

    [JsonProperty("host_name")]
    public string? HostName
    {
        get => VpnInfo.HostName;
        set => VpnInfo.HostName = value;
    }

    [JsonProperty("country")]
    public string? Country
    {
        get => VpnInfo.Country;
        set => VpnInfo.Country = value;
    }

    [JsonProperty("asn_org")]
    public string? AsnOrg
    {
        get => VpnInfo.AsnOrg;
        set => VpnInfo.AsnOrg = value;
    }

    [JsonProperty("ext_1")]
    public string? Ext1
    {
        get => VpnInfo.Ext1;
        set => VpnInfo.Ext1 = value;
    }

    [JsonProperty("ext_2")]
    public string? Ext2
    {
        get => VpnInfo.Ext2;
        set => VpnInfo.Ext2 = value;
    }

    [JsonProperty("create_at")]
    public DateTime CreateAt
    {
        get => VpnInfo.CreateAt;
        set => VpnInfo.CreateAt = value;
    }

    [JsonProperty("update_at")]
    public DateTime UpdateAt
    {
        get => VpnInfo.UpdateAt;
        set => VpnInfo.UpdateAt = value;
    }

    [JsonProperty("is_valid")]
    public int IsValid
    {
        get => VpnInfo.IsValid;
        set => VpnInfo.IsValid = value;
    }

    [JsonProperty("is_star")]
    public int IsStar
    {
        get => VpnInfo.IsStar;
        set => VpnInfo.IsStar = value;
    }
}
