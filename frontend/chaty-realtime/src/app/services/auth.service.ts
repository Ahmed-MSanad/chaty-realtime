import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { IApiResponse } from '../interfaces/iapi-response.interface';
import { IUser } from '../interfaces/iuser.interface';

@Service()
export class AuthService {
    private baseUrl = "http://localhost:5267/api/auth";
    private token = "token";
    isLoading = signal(false);
    private httpClient = inject(HttpClient)
    private router = inject(Router);

    register(data: FormData) : Observable<IApiResponse<string>>{
        return this.httpClient.post<IApiResponse<string>>(`${this.baseUrl}/register`, data);
    }

    login(data: FormData) : Observable<IApiResponse<string>>{
        return this.httpClient
        .post<IApiResponse<string>>(`${this.baseUrl}/login`, data)
        .pipe(
            tap((r) => {
                if(r._isSucceeded){
                    localStorage.setItem(this.token, r._data)
                }
                return r;
            })
        )
    }

    logout() : void{
        localStorage.removeItem(this.token);
        localStorage.removeItem('User');
        this.router.navigate(['/login']);
    }

    profile() : Observable<IApiResponse<IUser>>{
        return this.httpClient
        .get<IApiResponse<IUser>>(`${this.baseUrl}/profile`, {
            headers: {
                "Authorization": `Bearer ${this.getAccessToken}`
            }
        })
        .pipe(
            tap((r) => {
                if(r._isSucceeded){
                    localStorage.setItem('User', JSON.stringify(r._data))
                }
                return r;
            })
        )
    }

    get getAccessToken() : string | null{
        return localStorage.getItem(this.token) || '';
    }

    get currentUserDetails() : IUser | null{
        return JSON.parse(localStorage.getItem('User') || "{}");
    }

    isLoggedIn(): boolean{
        return !!localStorage.getItem(this.token);
    }
}
