import { Component, OnInit } from '@angular/core';
import { ApiService } from '../../services/api.service';
import { Prescription } from '../../models/models';

@Component({
  selector: 'app-prescription-upload',
  templateUrl: './prescription-upload.component.html',
  styleUrls: ['./prescription-upload.component.css']
})
export class PrescriptionUploadComponent implements OnInit {

  customerId:      number        = 1;
  selectedFile?:   File;
  prescriptions:   Prescription[] = [];
  successMessage   = '';
  errorMessage     = '';
  uploading        = false;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.loadPrescriptions();
  }

  onFileSelect(event: any): void {
    this.selectedFile = event.target.files[0];
  }

  upload(): void {
    if (!this.selectedFile) {
      this.errorMessage = 'Please select a file first.';
      return;
    }

    this.uploading    = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.api.uploadPrescription(this.customerId, this.selectedFile).subscribe({
      next: (res) => {
        this.uploading      = false;
        this.successMessage = res.message;
        this.selectedFile   = undefined;
        this.loadPrescriptions();
      },
      error: (err) => {
        this.uploading    = false;
        this.errorMessage = err.error || 'Upload failed. Please try again.';
      }
    });
  }

  loadPrescriptions(): void {
    this.api.getPrescriptionsByCustomer(this.customerId).subscribe(
      list => this.prescriptions = list
    );
  }
}
