import { NgModule } from '@angular/core';
import { BrowserModule, provideClientHydration } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { HomeComponent } from './home/home.component';
import { LayoutModule } from './layout/layout.module';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { HomePageComponent } from './home-page/home-page.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { BASE_API, BASE_IMAGE_API } from './core/token/baseUrl.token';
import { environment } from '../environments/environment';
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { apiInterceptor } from './core/interceptor/api.interceptor';
import { StoreModule } from '@ngrx/store';
import { store } from './redux/store';
import { EffectsModule } from '@ngrx/effects';
import { CatalogEffects } from './redux/catalog/catalog.effects';


@NgModule({
  declarations: [
    AppComponent,
    HomeComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    LayoutModule,
    BrowserAnimationsModule,
    HttpClientModule,
    StoreModule.forRoot(store),
    EffectsModule.forRoot([CatalogEffects])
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
      provide:HTTP_INTERCEPTORS,
      useClass:apiInterceptor,
      multi:true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
