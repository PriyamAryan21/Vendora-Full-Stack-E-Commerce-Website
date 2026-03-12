import { Component, OnInit } from '@angular/core';
import { ProductFilters, ProductResDto } from '../core/Models/catalog';
import { CatalogService } from '../core/Services/catalog.service';
import { BehaviorSubject, filter } from 'rxjs';

@Component({
  selector: 'app-products',
  templateUrl: './products.component.html',
  styleUrl: './products.component.css'
})
export class ProductsComponent implements OnInit {

  products:ProductResDto[]=[];
  initialFilters: ProductFilters = {
    pageIndex: 1,
    pageSize: 10
  };

  filters$ = new BehaviorSubject<ProductFilters>(this.initialFilters);

  maxPrice!:number;
  minPrice!:number;
  pageSize:number = 10;
  productCount!:number;

  constructor(private catalogService: CatalogService){}

  ngOnInit(): void {
    this.filters$.subscribe((filter)=>{
      this.catalogService.getProducts(filter).subscribe((res)=>{
        if(res.data?.data){
          this.products = res.data?.data;
        }
        if(res.data?.minPrice){
          this.minPrice = res.data?.minPrice
        }
        if(res.data?.maxPrice){
          this.maxPrice = res.data?.maxPrice
        }
        if(res.data?.count){
          this.productCount = res.data?.count
        }
      })
    })
  }

  display(pageIndex:number){
    this.initialFilters = {
      ...this.initialFilters,
      pageIndex:pageIndex
    }
    this.filters$.next(this.initialFilters)
  }

  filtersChanged(filters:any){
  this.initialFilters = {
    ...this.initialFilters,
    categoryIds: filters.categoryIds,
    brandIds: filters.brandIds,
    ratings: filters.ratings,
    maxPrice: filters.maxPrice,
    minPrice: filters.minPrice,
    inStock: filters.stockType
  }
  this.filters$.next(this.initialFilters);
  console.log(filters)
}
  
  sortFiltersChanged(filters:any){
    this.pageSize = filters.itemsToShow
    this.initialFilters = {
      ...this.initialFilters,
      pageSize:filters.itemsToShow,
      sort:filters.sortBy
    }
    this.filters$.next(this.initialFilters);
  }
}
