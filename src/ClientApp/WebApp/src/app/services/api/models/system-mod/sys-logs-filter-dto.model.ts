/**
 * 系统日志查询筛选
 */
export interface SysLogsFilterDto {
  /** 操作人名称 */
  actionUserName?: string | null;
  /** 操作对象名称 */
  targetName?: string | null;
  /** 操作类型 */
  actionType?: number | null;
  /** 开始时间 */
  startDate?: any | null;
  /** 结束时间 */
  endDate?: any | null;
  /** pageIndex */
  pageIndex?: any | null;
  /** pageSize */
  pageSize?: any | null;
}
