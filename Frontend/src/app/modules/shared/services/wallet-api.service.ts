import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';

export interface CategoryInput {
  name: string;
  type: 'E' | 'S';
}

export interface TransactionInput {
  title: string;
  value: number;
  categoryId: number;
}

interface RecordInfo {
  id: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface Category extends CategoryInput, RecordInfo {}
export interface Transaction extends TransactionInput, RecordInfo {}

export interface Page<T> {
  data: T[];
  totalData: number;
}

@Injectable({ providedIn: 'root' })
export class WalletApiService {
  private readonly http = inject(HttpClient);

  listTransactions(page: number, pageSize: number): Observable<Page<Transaction>> {
    return this.list<Transaction>('/api/transaction', page, pageSize);
  }

  listCategories(page: number, pageSize: number): Observable<Page<Category>> {
    return this.list<Category>('/api/category', page, pageSize);
  }

  categories(): Observable<Category[]> {
    return this.get<Category[]>('/api/category');
  }

  balance(): Observable<number> {
    return this.http.get<number>('/api/transaction/saldo');
  }

  transaction(id: number): Observable<Transaction> {
    return this.get<Transaction>(`/api/transaction/${id}`);
  }

  category(id: number): Observable<Category> {
    return this.get<Category>(`/api/category/${id}`);
  }

  createTransaction(input: TransactionInput): Observable<void> {
    return this.http.post<void>('/api/transaction', input);
  }

  updateTransaction(id: number, input: TransactionInput): Observable<void> {
    return this.http.put<void>(`/api/transaction/${id}`, input);
  }

  deleteTransaction(id: number): Observable<void> {
    return this.http.delete<void>(`/api/transaction/${id}`);
  }

  createCategory(input: CategoryInput): Observable<void> {
    return this.http.post<void>('/api/category', input);
  }

  updateCategory(id: number, name: string): Observable<void> {
    return this.http.put<void>(`/api/category/${id}`, { name });
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<void>(`/api/category/${id}`);
  }

  receipt(id: number): Observable<Blob> {
    return this.http.get(`/api/document/${id}/download`, { responseType: 'blob' });
  }

  private get<T>(url: string): Observable<T> {
    return this.http.get<{ data: T }>(url).pipe(map((response) => response.data));
  }

  private list<T>(url: string, page: number, pageSize: number): Observable<Page<T>> {
    return this.http.post<Page<T>>(`${url}/list`, { page: page - 1, quantityData: pageSize });
  }
}

export function errorMessage(error: unknown): string {
  if (error instanceof RangeError) return error.message;
  if (error instanceof HttpErrorResponse) {
    const errors = error.error?.errors;
    if (Array.isArray(errors) && errors.length) {
      return errors.join(' ');
    }

    switch (error.status) {
      case 0:
      case 502:
      case 503:
        return 'Não foi possível conectar ao serviço. Tente novamente em instantes.';
      case 400:
        return 'Confira os dados informados e tente novamente.';
      case 404:
        return 'O registro solicitado não foi encontrado.';
      case 504:
        return 'O serviço demorou para responder. Tente novamente.';
    }
  }
  return 'Não foi possível concluir a operação. Tente novamente.';
}