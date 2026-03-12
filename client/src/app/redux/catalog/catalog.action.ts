import { createAction, props } from "@ngrx/store";
import { BrandResDto, CategoryResDto } from "../../core/Models/catalog";

export const loadCategories = createAction('[Category] Load Categories');

export const loadCategoriesSuccess = createAction(
    '[Category] Load Categories Success',
    props<{categories:CategoryResDto[]}>()
)

export const loadCategoriesFailure = createAction(
    '[Category] Load Categories Failure',
    props<{error:any}>()
)

export const loadBrands = createAction('[Brand] Load Categories');

export const loadBrandSuccess = createAction(
    '[Brand] Load Brands Success',
    props<{brands:BrandResDto[]}>()
)

export const loadBrandFailure = createAction(
    '[Brand] Load Brands Failure',
    props<{error:any}>()
)