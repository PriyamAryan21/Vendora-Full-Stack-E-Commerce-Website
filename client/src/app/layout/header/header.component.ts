import { Component } from '@angular/core';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrl: './header.component.css'
})
export class HeaderComponent {
  categories:string[]=[
    'TV & Video',
    'Audio & Home Theatre',
    'Mobile',
    'Computers',
    'Camera & Photo',
    'Wearable Technology'
  ]

}
