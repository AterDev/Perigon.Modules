import { DataScopeType } from '../entity/data-scope-type.model';
import { SysDataScopeGroupMutationDto } from './sys-data-scope-group-mutation-dto.model';

/**
 * 数据权限范围写操作响应。
 */
export interface SysDataScopeMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** name */
  name: string;
  /** resourceCode */
  resourceCode: string;
  /** targetIds */
  targetIds: string[];
  /** 权限范围类型 */
  scopeType: DataScopeType;
  /** group */
  group: any;
  /** groupId */
  groupId: string;
}
