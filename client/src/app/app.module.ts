import { APP_INITIALIZER, NgModule } from '@angular/core';
import { BrowserModule, provideClientHydration } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { HomeComponent } from './home/home.component';
import { LayoutModule } from './layout/layout.module';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { BASE_API, BASE_IMAGE_API } from './core/token/baseUrl.token';
import { environment } from '../environments/environment';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { apiInterceptor } from './core/interceptor/api.interceptor';
import { StoreModule } from '@ngrx/store';
import { appEffects, store } from './redux/store';
import { EffectsModule } from '@ngrx/effects';
import { SharedModule } from './shared/shared.module';
import { appInitializer } from './core/helper/app.initializer';
import { AuthService } from './core/Services/auth.service';
import { JwtModule } from '@auth0/angular-jwt'
import { AuthInterceptor } from './core/interceptor/auth.interceptor';

@NgModule({
  declarations: [
    AppComponent,
    HomeComponent,
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    LayoutModule,
    BrowserAnimationsModule,
    HttpClientModule,
    StoreModule.forRoot(store),
    EffectsModule.forRoot(appEffects),
    SharedModule,
    JwtModule.forRoot({
      config:{
        tokenGetter: ()=> localStorage.getItem('accesstoken'),
        allowedDomains: ["example.com"],
        disallowedRoutes: ["http://example.com/examplebadroute/"]
      }
    })
  ],
  providers: [
    {
      provide:BASE_API,
      useValue:environment.baseApi
    },
    {
      provide:BASE_IMAGE_API,
      useValue:environment.imageBaseApi
    },
    {
      provide:APP_INITIALIZER,
      useFactory:appInitializer,
      multi:true,
      deps:[AuthService]
    },
    {
      provide:HTTP_INTERCEPTORS,
      useClass:apiInterceptor,
      multi:true
    },
    {
      provide : HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi:true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
