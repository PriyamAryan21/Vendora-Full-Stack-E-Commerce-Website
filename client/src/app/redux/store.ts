import { CatalogEffects } from "./catalog/catalog.effects";
import { catalogReducer, CatalogState } from "./catalog/catalog.reducer";
import { WishListEffects } from "./wishlist/wishlist.effects";
import { wishlistReducer, WishListState } from "./wishlist/wishlist.reducer";

export interface AppState{
    catalog:CatalogState
    wishlist:WishListState
}
export const store={
    catalogStore:catalogReducer,
    wishlistStore:wishlistReducer
}

export const appEffects = [CatalogEffects, WishListEffects]