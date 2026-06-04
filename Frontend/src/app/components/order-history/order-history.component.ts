import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Order } from '../../models/models';

@Component({
  selector: 'app-order-history',
  templateUrl: './order-history.component.html',
  styleUrls: ['./order-history.component.css']
})
export class OrderHistoryComponent implements OnInit {

  orders:          Order[]  = [];
  customerId       = 1;
  loading          = false;
  expandedOrderId?: number;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.loading = true;
    this.api.getOrdersByCustomer(this.customerId).subscribe({
      next: orders => { this.orders = orders; this.loading = false; },
      error: ()    => { this.loading = false; }
    });
  }

  toggleDetails(orderId: number): void {
    this.expandedOrderId = this.expandedOrderId === orderId ? undefined : orderId;
  }

  reorder(order: Order): void {
    alert(`Reorder: ${order.items.length} item(s) from Order #${order.orderId} added to cart.`);
  }

  statusClass(status: string): string {
    const map: Record<string, string> = {
      'Pending':    'status-pending',
      'Confirmed':  'status-confirmed',
      'Dispatched': 'status-dispatched',
      'Delivered':  'status-delivered',
      'Cancelled':  'status-cancelled'
    };
    return map[status] ?? '';
  }
}
