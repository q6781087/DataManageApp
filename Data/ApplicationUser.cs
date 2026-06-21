using Microsoft.AspNetCore.Identity;

namespace DataManageApp.Data;

public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// 用户真实姓名
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// 是否启用（false = 禁用）
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
