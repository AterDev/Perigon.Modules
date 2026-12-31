/**
 * 批量修改环境或分类。
 */
export interface ResourceBatchUpdateDto {
  /** 选中的资源 ID，单次 1 至 100 条。 */
  ids: string[];
  /** 目标环境 ID，省略时保留原环境。 */
  environmentId?: string | null;
  /** 目标分类 ID，设置后清除不属于目标分类的分组。 */
  categoryId?: string | null;
}
