/**
 * 批量删除资源。
 */
export interface ResourceBatchDeleteDto {
  /** 选中的资源 ID，单次 1 至 100 条。 */
  ids: string[];
}
