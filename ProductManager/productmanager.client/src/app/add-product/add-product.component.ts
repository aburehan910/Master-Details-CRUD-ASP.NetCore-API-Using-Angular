import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Product } from '../models/product';
import { ProductCategory } from '../models/product-category';
import { ProductService } from '../services/product.service';

@Component({
  selector: 'app-add-product',
  standalone: true,
  imports: [FormsModule, ReactiveFormsModule, CommonModule],
  templateUrl: './add-product.component.html',
  styleUrl: './add-product.component.css'
})
export class AddProductComponent implements OnInit {
  isEditMode: boolean = false;
  currentCategoryId: number = 0;

  isProductEditMode: boolean = false;
  editingProductIndex: number = -1;

  constructor(
    private service: ProductService,
    private router: Router,
    private activatedRoute: ActivatedRoute
  ) { }


  productList: Product[] = [];
  productObj: Product = { productID: 0, name: '', productNumber: '', color: '', standardCost: 0, listPrice: 0, weight: 0, size: 0, productCategoryID: 0 }
  productCateObj: ProductCategory = { name: '', productCategoryID: 0, products: [] }

  ngOnInit(): void {
    this.activatedRoute.params.subscribe(params => {
      const id = params['id'];
      if (id) {
        this.isEditMode = true;
        this.currentCategoryId = +id;
        this.loadCategoryData(this.currentCategoryId);
      }
    });
  }


  loadCategoryData(id: number) {
    this.service.getCategoryAndProductByCateId(id).subscribe(data => {
      this.productCateObj = data;
      this.productList = data.products || [];


      this.productObj = { productID: 0, name: '', productNumber: '', color: '', standardCost: 0, listPrice: 0, weight: 0, size: 0, productCategoryID: 0 };
    });
  }

  editProduct(product: Product, index: number) {
    this.isProductEditMode = true;
    this.editingProductIndex = index;
    this.productObj = { ...product };

    window.scrollTo(0, 0);
  }

  deleteProduct(p: Product, arry: any[]) {
    const row = arry.findIndex((obj) => obj.name == p.name && obj.color == p.color && obj.productNumber == p.productNumber)
    if (row > -1) {
      arry.splice(row, 1)
    }
    this.productObj = { productID: 0, name: '', productNumber: '', color: '', standardCost: 0, listPrice: 0, weight: 0, size: 0, productCategoryID: 0 }
    this.isProductEditMode = false;
    this.editingProductIndex = -1;
  }


  addNewProduct() {
    if (this.productObj.name != '' && this.productObj.name != null) {

      const categoryNameBeforeReset = this.productCateObj.name;

      if (this.isProductEditMode && this.editingProductIndex > -1) {

        this.productList[this.editingProductIndex] = { ...this.productObj };
        this.isProductEditMode = false;
        this.editingProductIndex = -1;

      } else {

        var expr = JSON.stringify(this.productObj);
        var obj: Product = JSON.parse(expr);

        if (this.isEditMode && this.currentCategoryId) {
          obj.productCategoryID = this.currentCategoryId;
        }

        this.productList.unshift(obj);
      }


      this.productObj = { productID: 0, name: '', productNumber: '', color: '', standardCost: 0, listPrice: 0, weight: 0, size: 0, productCategoryID: 0 };


      this.productCateObj.name = categoryNameBeforeReset;
    }
  }

  addCategory() {
    const cate: ProductCategory =
    {
      products: this.productList,
      name: this.productCateObj.name,
      productCategoryID: this.isEditMode ? this.currentCategoryId : 0
    }

    if (this.isEditMode) {
      this.service.updateCategoryWithProduct(this.currentCategoryId, cate).subscribe({
        next: x => {
          alert("Product Category Updated Successfully!");
          this.router.navigate(['products']);
        },
        error: err => {
          console.log(err);
          alert("Update Failed!");
        }
      });
    } else {
      this.service.postProduct(cate).subscribe({
        next: x => {
          console.log(x)
          alert("Product Category Added Successfully!");
          this.router.navigate(['products']);
        },
        error: err => {
          console.log(err);
          alert("Save Failed!");
        }
      });
    }
  }
}
