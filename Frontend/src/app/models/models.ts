// models.ts — All TypeScript interfaces matching backend DTOs

export interface Medicine {
  medicineId: number;
  name: string;
  description?: string;
  categoryName?: string;
  dosage?: string;
  packaging?: string;
  price: number;
  stockQuantity: number;
  requiresPrescription: boolean;
  imageUrl?: string;
}

export interface Category {
  categoryId: number;
  name: string;
  description?: string;
}

export interface Customer {
  customerId: number;
  fullName: string;
  email: string;
  phone?: string;
  address?: string;
}

export interface CartItem {
  medicine: Medicine;
  quantity: number;
}

export interface OrderItemInput {
  medicineId: number;
  quantity: number;
}

export interface CreateOrder {
  customerId: number;
  deliveryAddress: string;
  notes?: string;
  items: OrderItemInput[];
}

export interface OrderItemResponse {
  medicineName: string;
  quantity: number;
  unitPrice: number;
  subtotal: number;
}

export interface Order {
  orderId: number;
  customerName: string;
  orderDate: string;
  status: string;
  totalAmount: number;
  deliveryAddress?: string;
  items: OrderItemResponse[];
}

export interface Prescription {
  prescriptionId: number;
  customerId: number;
  fileName: string;
  filePath: string;
  uploadedAt: string;
  isVerified: boolean;
  orderId?: number;
}
