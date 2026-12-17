import { Routes } from '@angular/router';
import { authGuard } from './guards/auth-guard';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { appGuard } from './guards/app-guard';

export const routes: Routes = [
    {path: "", redirectTo: "home", pathMatch: 'full'},
    {path: "home", loadComponent: () => import('./components/home/home/home.component').then(x => x.HomeComponent), canActivate:[appGuard]},
    {path: "auth", loadComponent: () => import('./components/auth/auth/auth.component').then(x => x.AuthComponent), children:[
        {path: "login", loadComponent: () => import('./components/auth/login/login.component').then(x => x.LoginComponent), canActivate:[authGuard]},
        {path: "register", loadComponent: () => import('./components/auth/register/register.component').then(x => x.RegisterComponent), canActivate:[authGuard]},
    ]},
    {path: "app-not-found", component: NotFoundComponent},
    {path: "**", redirectTo: "app-not-found", pathMatch: 'full'}
];