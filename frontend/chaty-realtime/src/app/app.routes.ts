import { Routes } from '@angular/router';
import { authGuard } from './guards/auth-guard';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { appGuard } from './guards/app-guard';
import { HomeComponent } from './components/home/home/home.component';

export const routes: Routes = [
    {path: "", redirectTo: "home/chat", pathMatch: 'full'},
    {path: "home", component: HomeComponent, canActivate:[appGuard], children:[
        {path: "chat", loadComponent: () => import('./components/home/chat/chat.component').then(x => x.ChatComponent)}
    ]},
    {path: "auth", loadComponent: () => import('./components/auth/auth/auth.component').then(x => x.AuthComponent), canActivate:[authGuard], children:[
        {path: "login", loadComponent: () => import('./components/auth/login/login.component').then(x => x.LoginComponent)},
        {path: "register", loadComponent: () => import('./components/auth/register/register.component').then(x => x.RegisterComponent)},
    ]},
    {path: "app-not-found", component: NotFoundComponent},
    {path: "**", redirectTo: "app-not-found", pathMatch: 'full'}
];