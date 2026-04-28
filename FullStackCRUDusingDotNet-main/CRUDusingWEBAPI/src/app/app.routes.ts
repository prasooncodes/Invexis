import { Routes } from '@angular/router';
import { Login } from './auth/login/login';
import { ProductList } from './products/product-list/product-list';
import { ProductAdd } from './products/product-add/product-add';
import { ProductEdit } from './products/product-edit/product-edit';
import { authGuard } from './auth/auth.guard';

export const routes: Routes = [
    {path: '', component: Login},
    {path: 'login', component: Login},
    {path: 'productlist', component: ProductList, canActivate: [authGuard]},
    {path: 'productadd', component: ProductAdd, canActivate: [authGuard]},
    {path: 'productedit/:id', component: ProductEdit, canActivate: [authGuard]}
];
