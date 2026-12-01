/**
 * 用户与组织关联响应。
 */
export interface SysUserOrganizationMutationDto {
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
  /** organizationId */
  organizationId: string;
}
