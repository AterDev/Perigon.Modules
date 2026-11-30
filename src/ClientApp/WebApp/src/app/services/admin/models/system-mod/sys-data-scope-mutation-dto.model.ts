import { DataScopeType } from '../entity/data-scope-type.model';

export interface SysDataScopeMutationDto {
  id: string;
  createdTime: Date;
  updatedTime: Date;
  isDeleted: boolean;
  name: string;
  resourceCode: string;
  targetIds: string[];
  scopeType: DataScopeType;
  groupId: string;
}
