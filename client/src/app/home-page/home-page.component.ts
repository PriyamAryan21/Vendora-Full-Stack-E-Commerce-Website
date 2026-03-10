import { Component, Inject, signal } from '@angular/core';
import { OwlOptions } from 'ngx-owl-carousel-o';
import { CarouselModule } from 'ngx-owl-carousel-o';
import {MatCardModule} from '@angular/material/card';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import { CategoryResDto } from '../core/Models/catalog';
import { Store } from '@ngrx/store';
import { AppState } from '../redux/store';
import { selectCategories } from '../redux/catalog/catalog.selector';
import { BASE_IMAGE_API } from '../core/token/baseUrl.token';

@Component({
  standalone:true,
  selector: 'app-home-page',
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.css',
  imports:[
    CarouselModule,
    MatCardModule,
    CommonModule
  ]
})
export class HomePageComponent {
  categories$:Observable<CategoryResDto[]>;
    constructor(private store:Store<AppState>,@Inject(BASE_IMAGE_API) public serveApi:string){
      this.categories$ = this.store.select(selectCategories)
    }

  customOptions: OwlOptions = {
    loop: true,
    mouseDrag: false,
    touchDrag: false,
    pullDrag: false,
    dots: false,
    navSpeed: 700,
    navText: ['', ''],
    responsive: {
      0: {
        items: 1
      },
      400: {
        items: 2
      },
      740: {
        items: 4
      },
      940: {
        items: 6
      }
    },
    nav: false,
    autoplay:true,
    autoplaySpeed:1000
  }
  slidesStore = signal<any[]>([
    { id: 'slide-1', src: '/assets/Audio & Home Theater.png', alt: 'Audio & Home Theatre', title:"Audio & Home Theatre" },
    { id: 'slide-2', src: '/assets/Wearable Technology.png', alt: 'Wearable Technology', title:"Wearable Technology" },
    { id: 'slide-3', src: '/assets/Camera.png', alt: 'Camera', title:"Camera" },
    { id: 'slide-4', src: '/assets/Computers.png', alt: 'Computers', title:"Computers" },
    { id: 'slide-5', src: '/assets/TV & Video.png', alt: 'TV & Video', title:"TV & Video" },
    { id: 'slide-6', src: '/assets/mobile.png', alt: 'Mobile', title:"Mobile" },
  ]);
}
