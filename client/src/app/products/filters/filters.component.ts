import { Component } from '@angular/core';
import { BrandResDto, CategoryResDto } from '../../core/Models/catalog';

@Component({
  selector: 'app-filters',
  templateUrl: './filters.component.html',
  styleUrl: './filters.component.css'
})
export class FiltersComponent {
  categories:CategoryResDto[]=[
    {
      id:1,
      name:'TV',
      image:null
    },
    {
      id:2,
      name:'Mobile',
      image:null
    },{
      id:3,
      name:'Camera',
      image:null
    },{
      id:4,
      name:'Computer',
      image:null
    },
  ]

  brands:BrandResDto[]=[
    {
      id:1,
      name:'Xiaomi',
      image:null
    }
  ]
  minPrice=0;
  maxPrice=3000;

  selectedMinPrice=100;
  selectedMaxPrice=2500;

}
