import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductModel } from '../models/product-model';
import { environment } from '../environment/environment';

@Injectable({
  providedIn: 'root',
})
export class Product {
  // private apiUrl = 'http://localhost:5110/api/Product';
  environment = environment;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ProductModel[]> {
    return this.http.get<ProductModel[]>(this.environment.apiUrl);
  }

  getById(id: number): Observable<ProductModel> {
    return this.http.get<ProductModel>(`${this.environment.apiUrl}/${id}`);
  }

  create(product: any): Observable<string> {
    return this.http.post(this.environment.apiUrl, product, { responseType: 'text' });
  }

  update(id: number, product: any): Observable<string> {
    return this.http.put(`${this.environment.apiUrl}/${id}`, product, { responseType: 'text' });
  }

  delete(id: number): Observable<string> {
    return this.http.delete(`${this.environment.apiUrl}/${id}`, { responseType: 'text' });
  }
}
