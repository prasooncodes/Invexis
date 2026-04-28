import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { Product } from '../product';
import { ProductModel } from '../../models/product-model';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-product-list',
  imports: [CommonModule, RouterLink],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList implements OnInit {
  products: ProductModel[] = [];

  constructor(
    private cdr: ChangeDetectorRef,
    private productService: Product) {}

  loadProducts(): void {
    this.productService.getAll().subscribe((data) => {
      this.products = data;
      this.cdr.detectChanges();
    },
    (error) => {
      console.error('Error fetching products:', error);
    });
  }

  deleteProduct(id: number): void {
    if (confirm('Are you sure you want to delete this product?')) {
      this.productService.delete(id).subscribe(() => {
        alert('Product deleted successfully!');
        this.loadProducts(); // Refresh the product list after deletion
      },
      (error) => {
        console.error('Error deleting product:', error);
        alert('Failed to delete the product. Please try again.');
      });
    }
  }

  ngOnInit(): void {
    this.loadProducts();
  }
}
