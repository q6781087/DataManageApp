using System.ComponentModel.DataAnnotations;

namespace DataManageApp.Data;

/// <summary>
/// 分类表（支持二级）
/// </summary>
public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 父分类ID（null = 一级分类）
    /// </summary>
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }

    /// <summary>
    /// 子分类
    /// </summary>
    public ICollection<Category> Children { get; set; } = new List<Category>();

    /// <summary>
    /// 排序号
    /// </summary>
    public int SortOrder { get; set; }

    public bool IsEnabled { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // 导航属性
    public ICollection<WorkRecord> Records { get; set; } = new List<WorkRecord>();
}
