/**
 * 资源标签配置响应结构。
 */
export interface ResTagItemDto {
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
  /** color */
  color: string;
  /** icon */
  icon?: string | null;
}
