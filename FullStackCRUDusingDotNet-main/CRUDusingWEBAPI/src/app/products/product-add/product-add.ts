import { Component, OnInit } from '@angular/core';
import { Form, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Product } from '../product';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-product-add',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './product-add.html',
  styleUrl: './product-add.css',
})
export class ProductAdd {
  addForm: FormGroup;
  selectedFile: File | null = null;

  constructor(
    private router: Router,
    private fb: FormBuilder,
    private productService: Product) {
    this.addForm = this.fb.group({
      name: ['', Validators.required],
      price: ['', [Validators.required, Validators.min(1)]],
      userId: ['', Validators.required]
    });
  }

  onFileSelected(event: any): void {
    this.selectedFile = event.target.files[0];
  }

  onSubmit(): void {
    if(this.addForm.valid && this.selectedFile) {
      const formData = new FormData();
      formData.append('name', this.addForm.get('name')?.value);
      formData.append('price', this.addForm.get('price')?.value);
      formData.append('userId', this.addForm.get('userId')?.value);
      formData.append('image', this.selectedFile);
      this.productService.create(formData).subscribe({next: () => {
        alert('Product added successfully!');
        this.router.navigate(['/productlist']);
      },
      error: (error) => {
        console.error('Error adding product:', error);
        alert('Failed to add the product. Please try again.');
      }});
    }
    else {
      alert('Please fill in all required fields and select an image.');
    }
  }
}
