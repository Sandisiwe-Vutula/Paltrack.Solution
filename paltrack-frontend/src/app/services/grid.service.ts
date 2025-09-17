import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthService, ApiResponse } from './auth.service';

export interface GridItem {
  id: number;
  name: string;
  category: string;
  price: number;
  quantity: number;
  createdDate: string;
  description: string;
  isActive: boolean;
  supplier: string;
  status: string;
}

export interface GridResponse {
  data: GridItem[];
  totalCount: number;
  skip: number;
  take: number;
}

@Injectable({
  providedIn: 'root'
})
export class GridService {
  private baseUrl = 'https://localhost:44380/api';

  constructor(
    private http: HttpClient,
    private authService: AuthService
  ) { }

  getGridItems(skip: number = 0, take: number = 20, search?: string, sortField?: string, sortOrder?: string): Observable<ApiResponse<GridResponse>> {
    let params = new HttpParams()
      .set('skip', skip.toString())
      .set('take', take.toString());

    if (search) {
      params = params.set('search', search);
    }
    if (sortField) {
      params = params.set('sortField', sortField);
    }
    if (sortOrder) {
      params = params.set('sortOrder', sortOrder);
    }

    return this.http.get<ApiResponse<GridResponse>>(`${this.baseUrl}/grid/items`, {
      headers: this.authService.getAuthHeaders(),
      params: params
    }).pipe(
      catchError(this.handleError)
    );
  }
  
  exportToExcel(skip: number = 0, take: number = 0, search?: string, sortField?: string, sortOrder?: string): Observable<any> {
    let params = new HttpParams()
      .set('skip', skip.toString())
      .set('take', take.toString());

    if (search) {
      params = params.set('search', search);
    }
    if (sortField) {
      params = params.set('sortField', sortField);
    }
    if (sortOrder) {
      params = params.set('sortOrder', sortOrder);
    }

    return this.http.get(`${this.baseUrl}/grid/export/excel`, {
      headers: this.authService.getAuthHeaders(),
      params: params,
      responseType: 'blob'
    }).pipe(
      catchError(this.handleError)
    );
  }

  private handleError(error: any) {
    let errorMessage = 'An error occurred';
    
    if (error.error instanceof ErrorEvent) {
      errorMessage = error.error.message;
    } else {
      if (error.error && error.error.message) {
        errorMessage = error.error.message;
      } else if (error.message) {
        errorMessage = error.message;
      }
    }
    
    console.error('Grid Service Error:', error);
    return throwError(() => new Error(errorMessage));
  }
}

