using System.Text.Json.Serialization;

namespace Entity.ResourceMod;

/// <summary>资源属性定义配置。</summary>
public class ResDefinition : EntityBase
{
    /// <summary>资源定义名称。</summary>
    [StringLength(60)]
    public string Name { get; set; } = string.Empty;
    /// <summary>Material Icons 图标名称，以字符串形式持久化。</summary>
    [StringLength(60)]
    public string? Icon { get; set; }
    /// <summary>资源定义图标颜色。</summary>
    [StringLength(20)]
    public string Color { get; set; } = "#3f51b5";
    /// <summary>定义与属性的关联。</summary>
    [JsonIgnore]
    public ICollection<ResDefinitionPropertyMap> PropertyMaps { get; set; } = [];
    /// <summary>使用此定义的资源。</summary>
    public ICollection<Resource> Resources { get; set; } = [];
}
