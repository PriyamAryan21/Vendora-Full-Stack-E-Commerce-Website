import { Component, signal } from '@angular/core';
import { OwlOptions } from 'ngx-owl-carousel-o';
import { CarouselModule } from 'ngx-owl-carousel-o';
import {MatCardModule} from '@angular/material/card';
import { CommonModule } from '@angular/common';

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
