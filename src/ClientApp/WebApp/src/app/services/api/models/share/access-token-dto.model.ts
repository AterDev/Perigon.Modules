/**
 * 令牌信息
 */
export interface AccessTokenDto {
  /** accessToken */
  accessToken: string;
  /** refreshToken */
  refreshToken: string;
  /** 过期时间秒 */
  expiresIn: any;
  /** refreshExpiresIn */
  refreshExpiresIn: any;
}
