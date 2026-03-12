import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { loadBrandFailure, loadBrands, loadBrandSuccess, loadCategories, loadCategoriesFailure, loadCategoriesSuccess } from './catalog.action';
import { catchError, map, mergeMap, of } from 'rxjs';
import { CatalogService } from '../../core/Services/catalog.service';

@Injectable()
export class CatalogEffects {
  constructor(private action$: Actions, private catalogService:CatalogService) {}
  loadCategories$ = createEffect(() =>
    this.action$.pipe(
      ofType(loadCategories),
      mergeMap(() => 
        this.catalogService.getCategories().pipe(
            map((res)=>{
                return res.isSuccessed===true?loadCategoriesSuccess({categories:res.data?res.data:[]})
                :
                loadCategoriesFailure({error:res.message})
            }),
            catchError((error)=>of(loadCategoriesFailure({error})))
        )
    )
    )
  );

    loadBrands$ = createEffect(() =>
    this.action$.pipe(
      ofType(loadBrands),
      mergeMap(() => 
        this.catalogService.getBrands().pipe(
            map((res)=>{
                return res.isSuccessed===true?loadBrandSuccess({brands:res.data?res.data:[]})
                :
                loadBrandFailure({error:res.message})
            }),
            catchError((error)=>of(loadBrandFailure({error})))
        )
    )
    )
  );

}
