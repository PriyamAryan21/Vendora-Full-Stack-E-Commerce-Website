import { createReducer, on } from "@ngrx/store";
import { WishlistItem } from "../../core/Models/wishlist";
import { loadWishList, loadWishListFailure, loadWishListSuccess } from "./wishlist.action";

export interface WishListState{
    wishListItems: WishlistItem[],
    loading: boolean;
    error:any;
}

export const initialState : WishListState={
    wishListItems:[],
    loading:false,
    error:null
}

export const wishlistReducer = createReducer(
    initialState,
    on(loadWishList, (state) => {
        return{
            ...state,
            loading: true,
            error: null,
        }
    }),
    on(loadWishListSuccess, (state, { wishlistItems }) => ({
        ...state,
        loading: false,
        wishListItems:wishlistItems,
    })),
    on(loadWishListFailure, (state, { error }) => ({
        ...state,
        loading: false,
        error,
    })),
)