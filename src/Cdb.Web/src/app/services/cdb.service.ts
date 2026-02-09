import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CommandResultResponse,
  CdbCalculateRequest,
  CdbCalculateResult
} from './cdb-api.model';

@Injectable({ providedIn: 'root' })
export class CdbService {
  private readonly url = '/api/v1/cdb/calculate';

  constructor(private http: HttpClient) {}

  calculate(request: CdbCalculateRequest): Observable<CommandResultResponse<CdbCalculateResult>> {
    return this.http.post<CommandResultResponse<CdbCalculateResult>>(this.url, request);
  }
}
