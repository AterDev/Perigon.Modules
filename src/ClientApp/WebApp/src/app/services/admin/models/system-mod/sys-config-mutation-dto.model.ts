export interface SysConfigMutationDto {
  id: string;
  createdTime: Date;
  updatedTime: Date;
  isDeleted: boolean;
  key: string;
  value: string;
  description?: string | null;
  valid: boolean;
  isSystem: boolean;
  groupName: string;
}
