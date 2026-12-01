import { BaseService } from '../base.service';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ResEnvironmentItemDto } from '../models/resource-mod/res-environment-item-dto.model';
import { ResEnvironmentAddDto } from '../models/resource-mod/res-environment-add-dto.model';
import { ResEnvironmentUpdateDto } from '../models/resource-mod/res-environment-update-dto.model';
import { ResCategoryItemDto } from '../models/resource-mod/res-category-item-dto.model';
import { ResCategoryAddDto } from '../models/resource-mod/res-category-add-dto.model';
import { ResCategoryUpdateDto } from '../models/resource-mod/res-category-update-dto.model';
import { ResGroupItemDto } from '../models/resource-mod/res-group-item-dto.model';
import { ResGroupAddDto } from '../models/resource-mod/res-group-add-dto.model';
import { ResGroupUpdateDto } from '../models/resource-mod/res-group-update-dto.model';
import { ResTagItemDto } from '../models/resource-mod/res-tag-item-dto.model';
import { ResTagAddDto } from '../models/resource-mod/res-tag-add-dto.model';
import { ResTagUpdateDto } from '../models/resource-mod/res-tag-update-dto.model';
import { ResDefinitionPropertyItemDto } from '../models/resource-mod/res-definition-property-item-dto.model';
import { ResDefinitionPropertyAddDto } from '../models/resource-mod/res-definition-property-add-dto.model';
import { ResDefinitionPropertyUpdateDto } from '../models/resource-mod/res-definition-property-update-dto.model';
import { ResDefinitionItemDto } from '../models/resource-mod/res-definition-item-dto.model';
import { ResDefinitionAddDto } from '../models/resource-mod/res-definition-add-dto.model';
import { ResDefinitionUpdateDto } from '../models/resource-mod/res-definition-update-dto.model';
import { ResPermissionItemDto } from '../models/resource-mod/res-permission-item-dto.model';
import { ResPermissionUpdateDto } from '../models/resource-mod/res-permission-update-dto.model';
/**
 * 
 */
@Injectable({ providedIn: 'root' })
export class ResourceConfigurationService extends BaseService {
  /**
   * 查询资源环境。
   */
  environments(): Observable<ResEnvironmentItemDto[]> {
    const _url = `/api/ResourceConfiguration/environments`;
    return this.request<ResEnvironmentItemDto[]>('get', _url);
  }
  /**
   * 创建资源环境。
   * @param data ResEnvironmentAddDto
   */
  addEnvironment(data: ResEnvironmentAddDto): Observable<ResEnvironmentItemDto> {
    const _url = `/api/ResourceConfiguration/environments`;
    return this.request<ResEnvironmentItemDto>('post', _url, data);
  }
  /**
   * 更新资源环境。
   * @param id string
   * @param data ResEnvironmentUpdateDto
   */
  updateEnvironment(id: string, data: ResEnvironmentUpdateDto): Observable<ResEnvironmentItemDto> {
    const _url = `/api/ResourceConfiguration/environments/${id}`;
    return this.request<ResEnvironmentItemDto>('put', _url, data);
  }
  /**
   * 删除资源环境。
   * @param id string
   */
  deleteEnvironment(id: string): Observable<void> {
    const _url = `/api/ResourceConfiguration/environments/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 查询资源分类。
   */
  categories(): Observable<ResCategoryItemDto[]> {
    const _url = `/api/ResourceConfiguration/categories`;
    return this.request<ResCategoryItemDto[]>('get', _url);
  }
  /**
   * 创建资源分类。
   * @param data ResCategoryAddDto
   */
  addCategory(data: ResCategoryAddDto): Observable<ResCategoryItemDto> {
    const _url = `/api/ResourceConfiguration/categories`;
    return this.request<ResCategoryItemDto>('post', _url, data);
  }
  /**
   * 更新资源分类。
   * @param id string
   * @param data ResCategoryUpdateDto
   */
  updateCategory(id: string, data: ResCategoryUpdateDto): Observable<ResCategoryItemDto> {
    const _url = `/api/ResourceConfiguration/categories/${id}`;
    return this.request<ResCategoryItemDto>('put', _url, data);
  }
  /**
   * 删除资源分类。
   * @param id string
   */
  deleteCategory(id: string): Observable<void> {
    const _url = `/api/ResourceConfiguration/categories/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 查询资源分组。
   * @param categoryId string
   */
  groups(categoryId: string | null): Observable<ResGroupItemDto[]> {
    const _url = `/api/ResourceConfiguration/groups?categoryId=${categoryId ?? ''}`;
    return this.request<ResGroupItemDto[]>('get', _url);
  }
  /**
   * 创建资源分组。
   * @param data ResGroupAddDto
   */
  addGroup(data: ResGroupAddDto): Observable<ResGroupItemDto> {
    const _url = `/api/ResourceConfiguration/groups`;
    return this.request<ResGroupItemDto>('post', _url, data);
  }
  /**
   * 更新资源分组。
   * @param id string
   * @param data ResGroupUpdateDto
   */
  updateGroup(id: string, data: ResGroupUpdateDto): Observable<ResGroupItemDto> {
    const _url = `/api/ResourceConfiguration/groups/${id}`;
    return this.request<ResGroupItemDto>('put', _url, data);
  }
  /**
   * 删除资源分组。
   * @param id string
   */
  deleteGroup(id: string): Observable<void> {
    const _url = `/api/ResourceConfiguration/groups/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 查询资源标签。
   */
  tags(): Observable<ResTagItemDto[]> {
    const _url = `/api/ResourceConfiguration/tags`;
    return this.request<ResTagItemDto[]>('get', _url);
  }
  /**
   * 创建资源标签。
   * @param data ResTagAddDto
   */
  addTag(data: ResTagAddDto): Observable<ResTagItemDto> {
    const _url = `/api/ResourceConfiguration/tags`;
    return this.request<ResTagItemDto>('post', _url, data);
  }
  /**
   * 更新资源标签。
   * @param id string
   * @param data ResTagUpdateDto
   */
  updateTag(id: string, data: ResTagUpdateDto): Observable<ResTagItemDto> {
    const _url = `/api/ResourceConfiguration/tags/${id}`;
    return this.request<ResTagItemDto>('put', _url, data);
  }
  /**
   * 删除资源标签。
   * @param id string
   */
  deleteTag(id: string): Observable<void> {
    const _url = `/api/ResourceConfiguration/tags/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 查询资源定义属性。
   * @param name string
   */
  properties(name: string | null): Observable<ResDefinitionPropertyItemDto[]> {
    const _url = `/api/ResourceConfiguration/properties?name=${name ?? ''}`;
    return this.request<ResDefinitionPropertyItemDto[]>('get', _url);
  }
  /**
   * 创建资源定义属性。
   * @param data ResDefinitionPropertyAddDto
   */
  addProperty(data: ResDefinitionPropertyAddDto): Observable<ResDefinitionPropertyItemDto> {
    const _url = `/api/ResourceConfiguration/properties`;
    return this.request<ResDefinitionPropertyItemDto>('post', _url, data);
  }
  /**
   * 更新资源定义属性。
   * @param id string
   * @param data ResDefinitionPropertyUpdateDto
   */
  updateProperty(id: string, data: ResDefinitionPropertyUpdateDto): Observable<ResDefinitionPropertyItemDto> {
    const _url = `/api/ResourceConfiguration/properties/${id}`;
    return this.request<ResDefinitionPropertyItemDto>('put', _url, data);
  }
  /**
   * 删除资源定义属性。
   * @param id string
   */
  deleteProperty(id: string): Observable<void> {
    const _url = `/api/ResourceConfiguration/properties/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 查询资源定义。
   * @param name string
   */
  definitions(name: string | null): Observable<ResDefinitionItemDto[]> {
    const _url = `/api/ResourceConfiguration/definitions?name=${name ?? ''}`;
    return this.request<ResDefinitionItemDto[]>('get', _url);
  }
  /**
   * 创建资源定义。
   * @param data ResDefinitionAddDto
   */
  addDefinition(data: ResDefinitionAddDto): Observable<ResDefinitionItemDto> {
    const _url = `/api/ResourceConfiguration/definitions`;
    return this.request<ResDefinitionItemDto>('post', _url, data);
  }
  /**
   * 更新资源定义。
   * @param id string
   * @param data ResDefinitionUpdateDto
   */
  updateDefinition(id: string, data: ResDefinitionUpdateDto): Observable<ResDefinitionItemDto> {
    const _url = `/api/ResourceConfiguration/definitions/${id}`;
    return this.request<ResDefinitionItemDto>('put', _url, data);
  }
  /**
   * 删除资源定义。
   * @param id string
   */
  deleteDefinition(id: string): Observable<void> {
    const _url = `/api/ResourceConfiguration/definitions/${id}`;
    return this.request<void>('delete', _url);
  }
  /**
   * 查询资源分类权限。
   * @param environmentId string
   * @param categoryId string
   */
  permissions(environmentId: string, categoryId: string): Observable<ResPermissionItemDto[]> {
    const _url = `/api/ResourceConfiguration/permissions?environmentId=${environmentId ?? ''}&categoryId=${categoryId ?? ''}`;
    return this.request<ResPermissionItemDto[]>('get', _url);
  }
  /**
   * 设置资源分类权限。
   * @param data ResPermissionUpdateDto
   */
  setPermissions(data: ResPermissionUpdateDto): Observable<void> {
    const _url = `/api/ResourceConfiguration/permissions`;
    return this.request<void>('put', _url, data);
  }
}