import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Medicine, Category, Order } from '../../models/models';

@Component({
  selector: 'app-admin',
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.css']
})
export class AdminComponent implements OnInit {

  activeTab    = 'medicines';
  medicines:     Medicine[]  = [];
  categories:    Category[]  = [];
  orders:        Order[]     = [];
  prescriptions: any[]       = [];

  successMessage = '';
  errorMessage   = '';

  // New medicine form
  newMed = {
    name: '', description: '', categoryId: 0,
    dosage: '', packaging: '', price: 0,
    stockQuantity: 0, requiresPrescription: false
  };

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadMedicines();
    this.loadCategories();
  }

  setTab(tab: string): void {
    this.activeTab = tab;
    if (tab === 'orders')        this.loadOrders();
    if (tab === 'prescriptions') this.loadPrescriptions();
  }

  loadMedicines(): void {
    this.api.getMedicines().subscribe(m => this.medicines = m);
  }

  loadCategories(): void {
    this.api.getCategories().subscribe(c => this.categories = c);
  }

  loadOrders(): void {
    // Load orders for demo customer IDs 1 and 2
    this.api.getOrdersByCustomer(1).subscribe(o1 => {
      this.api.getOrdersByCustomer(2).subscribe(o2 => {
        this.orders = [...o1, ...o2]
          .sort((a, b) => new Date(b.orderDate).getTime() - new Date(a.orderDate).getTime());
      });
    });
  }

  loadPrescriptions(): void {
    this.api.getPrescriptionsByCustomer(1).subscribe(p1 => {
      this.api.getPrescriptionsByCustomer(2).subscribe(p2 => {
        this.prescriptions = [...p1, ...p2];
      });
    });
  }

  addMedicine(): void {
    if (!this.newMed.name || !this.newMed.price) {
      this.errorMessage = 'Name and price are required.';
      return;
    }
    this.errorMessage = '';
    this.api.createMedicine(this.newMed).subscribe({
      next: () => {
        this.successMessage = 'Medicine added successfully!';
        this.loadMedicines();
        this.newMed = { name: '', description: '', categoryId: 0, dosage: '', packaging: '', price: 0, stockQuantity: 0, requiresPrescription: false };
        setTimeout(() => this.successMessage = '', 3000);
      },
      error: () => this.errorMessage = 'Failed to add medicine.'
    });
  }

  deleteMedicine(id: number, name: string): void {
    if (!confirm(`Remove "${name}" from catalogue?`)) return;
    this.api.deleteMedicine(id).subscribe(() => {
      this.successMessage = `"${name}" removed.`;
      this.loadMedicines();
    });
  }

  updateOrderStatus(orderId: number, status: string): void {
    if (!status) return;
    this.api.updateOrderStatus(orderId, status).subscribe({
      next: () => {
        this.successMessage = `Order #${orderId} updated to "${status}"`;
        this.loadOrders();
        setTimeout(() => this.successMessage = '', 3000);
      },
      error: () => this.errorMessage = 'Failed to update order status.'
    });
  }

  verifyPrescription(id: number): void {
    this.api.verifyPrescription(id).subscribe({
      next: () => {
        this.successMessage = 'Prescription verified!';
        this.loadPrescriptions();
      },
      error: () => this.errorMessage = 'Failed to verify prescription.'
    });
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
