/**
 * Identity returned by an external authentication provider.
 */
export interface ExternalUserInfoDto {
  /** email */
  email?: string | null;
  /** name */
  name?: string | null;
}
