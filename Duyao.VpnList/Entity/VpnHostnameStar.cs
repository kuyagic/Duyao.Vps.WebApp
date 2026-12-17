using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Duyao.VpnList.Entity;

/// <summary>
/// 收藏的 hostname（与 vpn_info 的 is_star 星级收藏相互独立）
/// </summary>
[Table("vpn_hostname_star")]
public class VpnHostnameStar
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("host_name")]
    [MaxLength(256)]
    public string? HostName { get; set; }

    [Column("create_at")]
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
}
