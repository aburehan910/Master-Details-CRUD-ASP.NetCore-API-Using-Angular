import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ProductCategory } from '../models/product-category';
import { ProductService } from '../services/product.service';

@Component({
  selector: 'app-view-products',
  standalone: true,
  imports: [RouterLink, CommonModule],
  templateUrl: './view-products.component.html',
  styleUrl: './view-products.component.css'
})
export class ViewProductsComponent implements OnInit {
  list: ProductCategory[] = [];
  constructor(private service: ProductService) { }
  ngOnInit(): void {
    this.getlist();
  }
  getlist() {
    this.service.getAllproducts().subscribe(data => {
      this.list = data;
    })
  }
  onDelete(cate: ProductCategory) {
    const isConfirm = confirm("Are you sure to delete the record of " + cate.name)
    if (isConfirm) {
      this.service.deletecategoryAndProductsById(cate.productCategoryID)
        .subscribe((res) => {
          alert("Deleted successfully");
          this.getlist();
        })
    }
  }

}
