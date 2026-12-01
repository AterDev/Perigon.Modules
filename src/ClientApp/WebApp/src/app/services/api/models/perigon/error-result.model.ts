export interface ErrorResult {
  /** title */
  title: string;
  /** detail */
  detail?: string | null;
  /** status */
  status: any;
  /** traceId */
  traceId: string;
}
