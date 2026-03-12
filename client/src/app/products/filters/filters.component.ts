import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { BrandResDto, CategoryResDto } from '../../core/Models/catalog';
import { Observable, tap } from 'rxjs';
import { Store } from '@ngrx/store';
import { selectBrands, selectCategories } from '../../redux/catalog/catalog.selector';
import { loadBrands } from '../../redux/catalog/catalog.action';

@Component({
  selector: 'app-filters',
  templateUrl: './filters.component.html',
  styleUrl: './filters.component.css'
})
export class FiltersComponent implements OnInit {
  categories$:Observable<CategoryResDto[]>
  
  brands$:Observable<BrandResDto[]>
  
  constructor(private store:Store){
    this.categories$ = this.store.select(selectCategories);
    this.brands$ = this.store.select(selectBrands);
  }

  ngOnInit(): void {
      this.brands$.pipe(
        tap(brands=>{
          if(brands.length===0){
            this.store.dispatch(loadBrands());
          }
        })
      ).subscribe()
  }


  ratings=[
    {value: 5, selected: false},
    {value: 4, selected: false},
    {value: 3, selected: false},
    {value: 2, selected: false},
    {value: 1, selected: false}
  ]


  @Input() selectedCategoryIds:number[]=[];
  @Input() selectedBrandIds:number[]=[];
  @Input() selectedStockType:boolean=true;
  @Input() selectedRating:number[]=[];

  @Input() minPrice!:number;
  @Input() maxPrice!:number;
  @Input() selectedMinPrice!:number;
  @Input() selectedMaxPrice!:number;

  @Output() filtersChanged = new EventEmitter<any>();

  minPriceChange(priceData:any){
    this.selectedMinPrice = priceData.value;
    this.applyFilters();  
  }
  
  maxPriceChange(priceData:any){
    this.selectedMaxPrice = priceData.value;
    this.applyFilters();  
  }

  toggleRating(ratingValue:number){
    const index = this.selectedRating.indexOf(ratingValue);
    if(index === -1){
      this.selectedRating.push(ratingValue);
    }else{
      this.selectedRating.splice(index, 1);
    }
    this.applyFilters();
  }

  toggleCategory(categoryId:number){
    const index = this.selectedCategoryIds.indexOf(categoryId);
    if(index==-1){
      this.selectedCategoryIds.push(categoryId);
    }else{
      this.selectedCategoryIds.splice(index,1);
    }
    this.applyFilters();
  }
  
  toggleBrand(brandId:number){
    debugger
    const index = this.selectedBrandIds.indexOf(brandId);
    if(index==-1){
      this.selectedBrandIds.push(brandId);
    }else{
      this.selectedBrandIds.splice(index,1);
    }
    this.applyFilters();
  }

  toggleStock(value:boolean){
    this.selectedStockType=value;
    this.applyFilters();
  }
  

  applyFilters(){
    const selectedFilters ={
  categoryIds: this.selectedCategoryIds,
  brandIds: this.selectedBrandIds,
  minPrice: this.selectedMinPrice,
  maxPrice: this.selectedMaxPrice,
  stockType: this.selectedStockType,
  ratings: this.selectedRating
};

    this.filtersChanged.emit(selectedFilters);
  }

}
