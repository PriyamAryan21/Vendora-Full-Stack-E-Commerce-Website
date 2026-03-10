import { Component } from '@angular/core';

@Component({
  selector: 'app-products',
  templateUrl: './products.component.html',
  styleUrl: './products.component.css'
})
export class ProductsComponent {
  pageIndex!:number;
  display(pageIndex:number){
    this.pageIndex=pageIndex;
  }

  filters!:object;
  filtersChanged(filters:object){
    console.log(filters);
    this.filters=filters;
  }
  
  sortFilters!:object;
  sortFiltersChanged(filters:object){
    console.log(filters);
    this.sortFilters=filters;
  }

}
