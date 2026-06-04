import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { CartService } from '../../services/cart.service';
import { Medicine, Category } from '../../models/models';

@Component({
  selector: 'app-medicine-list',
  templateUrl: './medicine-list.component.html',
  styleUrls: ['./medicine-list.component.css']
})
export class MedicineListComponent implements OnInit {

  medicines:       Medicine[]  = [];
  categories:      Category[]  = [];
  selectedCategory?: number;
  searchText       = '';
  loading          = false;
  successMessage   = '';

  constructor(
    private api:  ApiService,
    private cart: CartService
  ) {}

  ngOnInit(): void {
    this.loadCategories();
    this.loadMedicines();
  }

  loadCategories(): void {
    this.api.getCategories().subscribe(cats => this.categories = cats);
  }

  loadMedicines(): void {
    this.loading = true;
    this.api.getMedicines(this.selectedCategory, this.searchText).subscribe({
      next: meds => { this.medicines = meds; this.loading = false; },
      error: ()  => { this.loading = false; }
    });
  }

  onSearch():         void { this.loadMedicines(); }
  onCategoryChange(): void { this.loadMedicines(); }

  clearFilters(): void {
    this.selectedCategory = undefined;
    this.searchText       = '';
    this.loadMedicines();
  }

  addToCart(medicine: Medicine): void {
    if (medicine.stockQuantity === 0) return;
    this.cart.addToCart(medicine);
    this.successMessage = `"${medicine.name}" added to cart!`;
    setTimeout(() => this.successMessage = '', 2500);
  }
}
