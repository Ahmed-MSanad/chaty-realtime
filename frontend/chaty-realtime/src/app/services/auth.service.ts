import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { IApiResponse } from '../interfaces/iapi-response.interface';
import { IUser } from '../interfaces/iuser.interface';
import { environment } from '../../environments/environment.development';

@Service()
export class AuthService {
    private baseUrl = `${environment.apiUrl}/auth`;
    private readonly tokenKey = 'token';
    private readonly userKey = 'User';
    isLoading = signal(false);
    private httpClient = inject(HttpClient)
    private router = inject(Router);
    readonly defaultUserImage = "default-user-image.jpg"

    register(data: FormData) : Observable<IApiResponse<string>>{
        return this.httpClient.post<IApiResponse<string>>(`${this.baseUrl}/register`, data);
    }

    login(data: FormData) : Observable<IApiResponse<string>>{
        return this.httpClient
        .post<IApiResponse<string>>(`${this.baseUrl}/login`, data)
        .pipe(
            tap((r) => {
                if(r._isSucceeded){
                    localStorage.setItem(this.tokenKey, r._data)
                }
                return r;
            })
        )
    }

    profile() : Observable<IApiResponse<IUser>>{
        return this.httpClient
        .get<IApiResponse<IUser>>(`${this.baseUrl}/profile`)
        .pipe(
            tap((r) => {
                if(r._isSucceeded){
                    localStorage.setItem(this.userKey, JSON.stringify(r._data))
                }
                return r;
            })
        )
    }

    get getAccessToken() : string | null{
        return localStorage.getItem(this.tokenKey) || '';
    }

    get currentUserDetails() : IUser | null{
        return JSON.parse(localStorage.getItem(this.userKey) || "{}");
    }

    isLoggedIn(): boolean{
        return !!this.getAccessToken;
    }

    clearSession(): void {
        localStorage.removeItem(this.tokenKey);
        localStorage.removeItem(this.userKey);
    }

    logout() : void{
        this.clearSession();
        this.router.navigate(['/auth/login']);
    }
}
