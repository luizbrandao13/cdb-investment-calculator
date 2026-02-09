export interface CdbCalculateRequest {
  initialValue: number;
  months: number;
}

export interface CdbCalculateResult {
  grossValue: number;
  netValue: number;
  taxRate: number;
}

export interface ApiError {
  key: string;
  message: string;
}

export interface CommandResultResponse<T> {
  success: boolean;
  errors: ApiError[];
  result: T | null;
}
