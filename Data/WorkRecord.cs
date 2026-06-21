using System.ComponentModel.DataAnnotations;

namespace DataManageApp.Data;

/// <summary>
/// 工单/记录表
/// </summary>
public class WorkRecord
{
    public int Id { get; set; }

    /// <summary>
    /// 所属分类
    /// </summary>
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    /// <summary>
    /// 印刷方式
    /// </summary>
    [MaxLength(100)]
    public string PrintMethod { get; set; } = string.Empty;

    /// <summary>
    /// 袋宽
    /// </summary>
    [MaxLength(50)]
    public string BagWidth { get; set; } = string.Empty;

    /// <summary>
    /// 袋高
    /// </summary>
    [MaxLength(50)]
    public string BagHeight { get; set; } = string.Empty;

    /// <summary>
    /// 底部
    /// </summary>
    [MaxLength(50)]
    public string Bottom { get; set; } = string.Empty;

    /// <summary>
    /// 款式
    /// </summary>
    [MaxLength(100)]
    public string Style { get; set; } = string.Empty;

    /// <summary>
    /// 材质
    /// </summary>
    [MaxLength(100)]
    public string Material { get; set; } = string.Empty;

    /// <summary>
    /// 数量
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// 工艺
    /// </summary>
    [MaxLength(200)]
    public string Process { get; set; } = string.Empty;

    /// <summary>
    /// 气阀
    /// </summary>
    [MaxLength(100)]
    public string AirValve { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// 创建人ID
    /// </summary>
    public string CreatedById { get; set; } = string.Empty;
    public ApplicationUser? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? UpdatedAt { get; set; }
}
