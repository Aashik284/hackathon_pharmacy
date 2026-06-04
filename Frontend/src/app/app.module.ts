import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule }              from './app-routing.module';
import { AppComponent }                  from './app.component';
import { NavbarComponent }               from './components/navbar/navbar.component';
import { HomeComponent }                 from './components/home/home.component';
import { MedicineListComponent }         from './components/medicine-list/medicine-list.component';
import { CartComponent }                 from './components/cart/cart.component';
import { OrderHistoryComponent }         from './components/order-history/order-history.component';
import { PrescriptionUploadComponent }   from './components/prescription-upload/prescription-upload.component';
import { AdminComponent }                from './components/admin/admin.component';

@NgModule({
  declarations: [
    AppComponent,
    NavbarComponent,
    HomeComponent,
    MedicineListComponent,
    CartComponent,
    OrderHistoryComponent,
    PrescriptionUploadComponent,
    AdminComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
