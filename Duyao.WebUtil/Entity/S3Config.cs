namespace Duyao.WebUtil.Entity;

public class S3Config
{
    public string Name { get; set; } = "";
    public string Key { get; set; } = "";
    public string Secret { get; set; } = "";
    public string Region { get; set; } = "";
    public string Url { get; set; } = "";
    public string Bkt { get; set; } = "";
    public string Redirect { get; set; } = "1";
    public string? PathPrefix { get; set; }//限制只能读取以这个开头的path key
}
