import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { CartItem, Medicine } from '../models/models';

@Injectable({ providedIn: 'root' })
export class CartService {

  private items: CartItem[] = [];
  private cartSubject = new BehaviorSubject<CartItem[]>([]);

  // Any component can subscribe to cart changes
  cart$ = this.cartSubject.asObservable();

  addToCart(medicine: Medicine, quantity: number = 1): void {
    const existing = this.items.find(i => i.medicine.medicineId === medicine.medicineId);
    if (existing) {
      existing.quantity += quantity;
    } else {
      this.items.push({ medicine, quantity });
    }
    this.cartSubject.next([...this.items]);
  }

  removeFromCart(medicineId: number): void {
    this.items = this.items.filter(i => i.medicine.medicineId !== medicineId);
    this.cartSubject.next([...this.items]);
  }

  updateQuantity(medicineId: number, quantity: number): void {
    const item = this.items.find(i => i.medicine.medicineId === medicineId);
    if (item) {
      item.quantity = quantity;
      if (item.quantity <= 0) this.removeFromCart(medicineId);
    }
    this.cartSubject.next([...this.items]);
  }

  clearCart(): void {
    this.items = [];
    this.cartSubject.next([]);
  }

  getTotal(): number {
    return this.items.reduce((sum, i) => sum + i.medicine.price * i.quantity, 0);
  }

  getItemCount(): number {
    return this.items.reduce((sum, i) => sum + i.quantity, 0);
  }

  hasPrescriptionItems(): boolean {
    return this.items.some(i => i.medicine.requiresPrescription);
  }
}
