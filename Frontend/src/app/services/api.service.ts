import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Medicine, Category, Customer, CreateOrder, Order, Prescription } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ApiService {

  private base = 'http://localhost:5000/api';

  constructor(private http: HttpClient) {}

  // ── Categories ─────────────────────────────────────────
  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.base}/categories`);
  }

  // ── Medicines ──────────────────────────────────────────
  getMedicines(categoryId?: number, search?: string): Observable<Medicine[]> {
    let params = new HttpParams();
    if (categoryId) params = params.set('categoryId', categoryId);
    if (search)     params = params.set('search', search);
    return this.http.get<Medicine[]>(`${this.base}/medicines`, { params });
  }

  getMedicineById(id: number): Observable<Medicine> {
    return this.http.get<Medicine>(`${this.base}/medicines/${id}`);
  }

  createMedicine(data: any): Observable<any> {
    return this.http.post(`${this.base}/medicines`, data);
  }

  updateStock(id: number, qty: number): Observable<any> {
    return this.http.put(`${this.base}/medicines/${id}/stock`, qty);
  }

  deleteMedicine(id: number): Observable<any> {
    return this.http.delete(`${this.base}/medicines/${id}`);
  }

  // ── Customers ──────────────────────────────────────────
  getCustomerById(id: number): Observable<Customer> {
    return this.http.get<Customer>(`${this.base}/customers/${id}`);
  }

  createCustomer(data: any): Observable<Customer> {
    return this.http.post<Customer>(`${this.base}/customers`, data);
  }

  // ── Orders ─────────────────────────────────────────────
  placeOrder(order: CreateOrder): Observable<any> {
    return this.http.post(`${this.base}/orders`, order);
  }

  getOrdersByCustomer(customerId: number): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.base}/orders/customer/${customerId}`);
  }

  updateOrderStatus(orderId: number, status: string): Observable<any> {
    return this.http.put(
      `${this.base}/orders/${orderId}/status`,
      JSON.stringify(status),
      { headers: { 'Content-Type': 'application/json' } }
    );
  }

  // ── Prescriptions ──────────────────────────────────────
  uploadPrescription(customerId: number, file: File): Observable<any> {
    const form = new FormData();
    form.append('customerId', customerId.toString());
    form.append('file', file);
    return this.http.post(`${this.base}/prescriptions/upload`, form);
  }

  getPrescriptionsByCustomer(customerId: number): Observable<Prescription[]> {
    return this.http.get<Prescription[]>(`${this.base}/prescriptions/customer/${customerId}`);
  }

  verifyPrescription(id: number): Observable<any> {
    return this.http.put(`${this.base}/prescriptions/${id}/verify`, {});
  }
}
