//import { NgModule } from '@angular/core';
//import { RouterModule, Routes } from '@angular/router';
//import { AddProductComponent } from './add-product/add-product.component';
//import { EditProductComponent } from './edit-product/edit-product.component';
//import { ViewProductsComponent } from './view-products/view-products.component';
//import { HomeComponent } from './home/home.component';

////export const routes: Routes = [
////  { path: "", component: ViewProductsComponent },
////  { path: "products", component: ViewProductsComponent },
////  { path: "addproduct", component: AddProductComponent },
////  { path: "addproduct/edit/:id", component: EditProductComponent }
////];

//const routes: Routes = [
//  { path: '', component: HomeComponent, pathMatch: 'full' },
//  { path: 'home', component: HomeComponent },
//  { path: 'products', component: ViewProductsComponent },
//  { path: 'addProduct', component: AddProductComponent },
//  { path: 'addProduct/edit/:id', component: EditProductComponent },

//  { path: '**', redirectTo: '' }
//];


//@NgModule({
//  imports: [RouterModule.forRoot(routes)],
//  exports: [RouterModule]
//})
//export class AppRoutingModule { }

// app.routing.module.ts

import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AddProductComponent } from './add-product/add-product.component';
// EditProductComponent ইম্পোর্ট করা থাকবে, তবে রাউটে ব্যবহার হবে না
import { EditProductComponent } from './edit-product/edit-product.component';
import { ViewProductsComponent } from './view-products/view-products.component';
import { HomeComponent } from './home/home.component';

const routes: Routes = [
  { path: '', component: HomeComponent, pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'products', component: ViewProductsComponent },
  { path: 'addProduct', component: AddProductComponent },

  // 👈 এই লাইনটি পরিবর্তন করা হয়েছে: EditProductComponent এর পরিবর্তে AddProductComponent ব্যবহার করা হয়েছে
  { path: 'addProduct/edit/:id', component: AddProductComponent },

  { path: '**', redirectTo: '' }
];


@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
