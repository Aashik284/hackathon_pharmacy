import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CartService } from '../../services/cart.service';
import { ApiService } from '../../services/api.service';
import { CartItem } from '../../models/models';

@Component({
  selector: 'app-cart',
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.css']
})
export class CartComponent implements OnInit {

  cartItems:       CartItem[] = [];
  total            = 0;
  customerId       = 1;           // Replace with logged-in user ID when auth is added
  deliveryAddress  = '';
  notes            = '';
  loading          = false;
  errorMessage     = '';
  orderPlaced      = false;
  lastOrderId?: number;

  constructor(
    public  cartService: CartService,
    private api:         ApiService,
    private router:      Router
  ) {}

  ngOnInit(): void {
    this.cartService.cart$.subscribe(items => {
      this.cartItems = items;
      this.total     = this.cartService.getTotal();
    });
  }

  updateQty(medicineId: number, event: any): void {
    const qty = parseInt(event.target.value, 10);
    if (qty > 0) this.cartService.updateQuantity(medicineId, qty);
  }

  removeItem(medicineId: number): void {
    this.cartService.removeFromCart(medicineId);
  }

  checkout(): void {
    if (!this.deliveryAddress.trim()) {
      this.errorMessage = 'Please enter a delivery address.';
      return;
    }
    if (this.cartItems.length === 0) {
      this.errorMessage = 'Your cart is empty.';
      return;
    }

    this.loading      = true;
    this.errorMessage = '';

    const order = {
      customerId:      this.customerId,
      deliveryAddress: this.deliveryAddress,
      notes:           this.notes,
      items:           this.cartItems.map(i => ({
        medicineId: i.medicine.medicineId,
        quantity:   i.quantity
      }))
    };

    this.api.placeOrder(order).subscribe({
      next: (res) => {
        this.loading     = false;
        this.orderPlaced = true;
        this.lastOrderId = res.orderId;
        this.cartService.clearCart();
      },
      error: (err) => {
        this.loading = false;
        if (err.error?.requiresPrescription) {
          this.errorMessage = `${err.error.message} — Items: ${err.error.medicines.join(', ')}`;
        } else {
          this.errorMessage = err.error?.message || 'Failed to place order. Please try again.';
        }
      }
    });
  }

  goToOrders(): void {
    this.router.navigate(['/orders']);
  }
}
