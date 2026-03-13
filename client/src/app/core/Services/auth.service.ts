import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, catchError, map, of } from 'rxjs';
import { ResponseDto } from '../Models/response';
import { UserDto } from '../Models/user';
import { LoginReq, LoginResData, RegisterUserData } from '../Models/auth';
import { JwtHelperService } from '@auth0/angular-jwt'


@Injectable({
  providedIn: 'root'
})
export class AuthService {
  isUserLoggedIn:BehaviorSubject<boolean> = new BehaviorSubject(false);
  private userDetail = new BehaviorSubject<UserDto|null|undefined>(undefined);
  constructor(private http:HttpClient,
    private jwtHelper:JwtHelperService
  ) {}

  UserLoggedIn(){
    return this.userDetail.value && this.jwtHelper.isTokenExpired(this.getAccessToken());
  }

  getLoggedInUserDetail(){
    return this.userDetail.value;
  }

  Login(credential:LoginReq){
    return this.http.post<ResponseDto<LoginResData>>('auth/login', credential).pipe(
      map((res)=>{
        if(res.isSuccessed==true){
          res.data?.accessToken!==undefined && localStorage.setItem('accesstoken', res.data?.accessToken);
          res.data?.refreshToken!==undefined && localStorage.setItem('refreshtoken', res.data?.refreshToken);
          this.userDetail.next(res.data?.userData)
          this.isUserLoggedIn.next(true);
        }
        return res;
      })
    )
  }

  RegisterUser(userData:RegisterUserData){
    return this.http.post<ResponseDto<null>>('auth/register', userData);
  }

  LogOut(){
    return this.http.get<ResponseDto<null>>('auth/revoke').pipe(
      map((res)=>{
        if(res.isSuccessed){
          localStorage.setItem('accesstoken',''),
          localStorage.setItem('refreshtoken','');
          this.userDetail.next(undefined);
          this.isUserLoggedIn.next(false);
        }
      })
    )
  }

  refreshUser(){
    var accessToken = localStorage.getItem('accesstoken');
    var refreshToken = localStorage.getItem('refreshtoken');

    return this.http.post<ResponseDto<LoginResData>>('auth/refresh',{
      accessToken,
      refreshToken
    }).pipe(
      map((res)=>{
        if(res.isSuccessed == true){
          res.data?.accessToken!==undefined && localStorage.setItem('accesstoken',res.data?.accessToken);
          res.data?.refreshToken!==undefined && localStorage.setItem('refreshtoken',res.data?.refreshToken);
          this.userDetail.next(res.data?.userData)
          this.isUserLoggedIn.next(true);
        }
        else{
          localStorage.setItem('accesstoken','')
          localStorage.setItem('refreshtoken','');
          this.userDetail.next(undefined);
          this.isUserLoggedIn.next(false);
          
        }
        return true;
      }),
      catchError(()=>{
        localStorage.setItem("accesstoken",'');
        localStorage.setItem("refreshtoken",'');
        this.userDetail.next(undefined);
        this.isUserLoggedIn.next(false);
        return of(false);
      })
    )
  }

  getAccessToken(){
    return localStorage.getItem("acccesstoken");
  }
  getRefreshToken(){
    return localStorage.getItem("refreshtoken");
  }
}
