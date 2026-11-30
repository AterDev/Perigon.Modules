import { SysDataScopeMutationDto } from './sys-data-scope-mutation-dto.model';

export interface SysDataScopeGroupMutationDto {
  id: string;
  createdTime: Date;
  updatedTime: Date;
  isDeleted: boolean;
  name: string;
  description?: string | null;
  isEnabled: boolean;
  dataScopes: SysDataScopeMutationDto[];
  users: { id: string; userId: string; dataScopeGroupId: string }[];
}
