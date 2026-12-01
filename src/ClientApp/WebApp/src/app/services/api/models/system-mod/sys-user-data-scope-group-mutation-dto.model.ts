/**
 * 用户与数据权限组关联响应。
 */
export interface SysUserDataScopeGroupMutationDto {
  /** id */
  id: string;
  /** createdTime */
  createdTime: Date;
  /** updatedTime */
  updatedTime: Date;
  /** isDeleted */
  isDeleted: boolean;
  /** userId */
  userId: string;
  /** dataScopeGroupId */
  dataScopeGroupId: string;
}
