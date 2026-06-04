import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { HomeComponent }                 from './components/home/home.component';
import { MedicineListComponent }         from './components/medicine-list/medicine-list.component';
import { CartComponent }                 from './components/cart/cart.component';
import { OrderHistoryComponent }         from './components/order-history/order-history.component';
import { PrescriptionUploadComponent }   from './components/prescription-upload/prescription-upload.component';
import { AdminComponent }                from './components/admin/admin.component';

const routes: Routes = [
  { path: '',             component: HomeComponent },
  { path: 'medicines',    component: MedicineListComponent },
  { path: 'cart',         component: CartComponent },
  { path: 'orders',       component: OrderHistoryComponent },
  { path: 'prescription', component: PrescriptionUploadComponent },
  { path: 'admin',        component: AdminComponent },
  { path: '**',           redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
