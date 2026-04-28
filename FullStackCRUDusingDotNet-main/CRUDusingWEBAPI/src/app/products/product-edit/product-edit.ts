import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Product } from '../product';
import { Router } from '@angular/router';

@Component({
  selector: 'app-product-edit',
  imports: [CommonModule, RouterLink, ReactiveFormsModule],
  templateUrl: './product-edit.html',
  styleUrl: './product-edit.css',
})
export class ProductEdit implements OnInit {
  editForm! : FormGroup;
  productId! : number;
  selectedFile: File | null = null;

  constructor(private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    private productService: Product) {
    this.editForm = this.fb.group({
      id: [0],
      name: ['', Validators.required],
      price: ['', [Validators.required, Validators.min(1)]],
      userId: ['', Validators.required]
    });
  }


  ngOnInit(): void {
    this.productId = Number(this.route.snapshot.paramMap.get('id'));
    if(this.productId) {
      this.productService.getById(this.productId).subscribe((product) => {
        this.editForm.patchValue(product);
      });
    }
  }

  onFileSelected(event: any): void {
    if(event.target.files && event.target.files.length > 0) {
      this.selectedFile = event.target.files[0];
    }
  }

  onSubmit(): void {
    console.log('OnSubmit clicked! Form valid:', this.editForm.valid);
    if (this.editForm.valid) {
      const formData = new FormData();
      formData.append('Id', this.editForm.get('id')?.value);
      formData.append('Name', this.editForm.get('name')?.value);
      formData.append('Price', this.editForm.get('price')?.value);
      formData.append('UserId', this.editForm.get('userId')?.value);
      if(this.selectedFile) {
        formData.append('Image', this.selectedFile);
      }
      if (this.productId) {
        this.productService.update(this.productId, formData).subscribe(() => {
          alert('Product updated successfully!');
          this.router.navigate(['/productlist']);
        },
        (error) => {
          console.error('Error updating product:', error);
          alert('Failed to update the product. Please try again.');
        }
      );
      }
    }
  }
}