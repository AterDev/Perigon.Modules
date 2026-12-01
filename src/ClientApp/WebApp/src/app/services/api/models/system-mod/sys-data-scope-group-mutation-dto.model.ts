import { SysDataScopeMutationDto } from './sys-data-scope-mutation-dto.model';
import { SysUserDataScopeGroupMutationDto } from './sys-user-data-scope-group-mutation-dto.model';

/**
 * 数据权限组写操作响应。
 */
export interface SysDataScopeGroupMutationDto {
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
  /** description */
  description?: string | null;
  /** isEnabled */
  isEnabled: boolean;
  /** dataScopes */
  dataScopes: SysDataScopeMutationDto[];
  /** users */
  users: SysUserDataScopeGroupMutationDto[];
}
