import { ResourceBrowseOptionDto } from './resource-browse-option-dto.model';

/**
 * 用户资源浏览可用筛选项。
 */
export interface ResourceBrowseOptionsDto {
  /** environments */
  environments: ResourceBrowseOptionDto[];
  /** definitions */
  definitions: ResourceBrowseOptionDto[];
  /** categories */
  categories: ResourceBrowseOptionDto[];
}
