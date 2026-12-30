/**
 * 资源列表查询筛选条件。
 */
export interface ResourceFilterDto {
  /** 按环境 ID 筛选。 */
  environmentId?: string | null;
  /** 按分类 ID 筛选。 */
  categoryId?: string | null;
  /** 按分组 ID 筛选。 */
  groupId?: string | null;
  /** 按资源定义 ID 筛选。 */
  definitionId?: string | null;
  /** 按标签名称筛选。 */
  tagName?: string | null;
  /** 在资源名称、资源定义名称、标签名称和属性值中进行关键字搜索；少于两个字符时不执行关键字搜索。 */
  searchKey?: string | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
