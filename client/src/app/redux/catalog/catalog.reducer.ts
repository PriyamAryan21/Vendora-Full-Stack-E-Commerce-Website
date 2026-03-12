import { createReducer, on } from "@ngrx/store";
import { BrandResDto, CategoryResDto } from "../../core/Models/catalog";
import { loadBrandFailure, loadBrands, loadBrandSuccess, loadCategories, loadCategoriesFailure, loadCategoriesSuccess } from "./catalog.action";

export interface CatalogState{
    categories:CategoryResDto[],
    brands:BrandResDto[],
    error:any
}

const initialState:CatalogState={
    categories:[],
    brands:[],
    error:null
}

export const catalogReducer = createReducer(
    initialState,
    on(loadCategories,(state)=>({...state})),
    on(loadCategoriesSuccess,(state,{categories})=>(
        {
            ...state,
            categories,
            error:null
        }
    )),
    on(loadCategoriesFailure,(state,{error})=>(
        {
            ...state,
            error
        }
    )),
    on(loadBrands,(state)=>({...state})),
    on(loadBrandSuccess,(state,{brands})=>(
        {
            ...state,
            brands,
            error:null
        }
    )),
    on(loadBrandFailure,(state,{error})=>(
        {
            ...state,
            error
        }
    ))
)