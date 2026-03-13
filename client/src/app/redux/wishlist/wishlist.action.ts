import { createAction, props } from "@ngrx/store";
import { WishlistItem } from "../../core/Models/wishlist";

export const loadWishList = createAction('[Wishlist] Load Wishlist');
export const loadWishListSuccess = createAction('[Wishlist] Load Wishlist Success',props<{wishlistItems:WishlistItem[]}>());
export const loadWishListFailure = createAction('[Wishlist] Load Wishlist Failure',props<{error:any}>());

export const AddToWishList = createAction('[Wishlist] Add to Wishlist',props<{productId:number}>());
export const RemoveFromWishList = createAction('[Wishlist] Remove to Wishlist',props<{productId:number}>());