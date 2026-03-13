import { Injectable } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { WishlistService } from '../../core/Services/wishlist.service';
import {
  AddToWishList,
  loadWishList,
  loadWishListFailure,
  loadWishListSuccess,
  RemoveFromWishList,
} from './wishlist.action';
import { catchError, map, mergeMap, of, switchMap } from 'rxjs';

@Injectable()
export class WishListEffects {
  constructor(
    private actions$: Actions,
    private wishlistService: WishlistService
  ) {}

  loadWishlist$ = createEffect(() =>
    this.actions$.pipe(
      ofType(loadWishList),
      mergeMap(() =>
        this.wishlistService.getWishList().pipe(
          map((res) => loadWishListSuccess({ wishlistItems: res })),
          catchError((error) => of(loadWishListFailure({ error })))
        )
      )
    )
  );

  addProductToWishlist$ = createEffect(() =>
    this.actions$.pipe(
      ofType(AddToWishList),
      mergeMap(({ productId }) =>
        this.wishlistService.addToWishList(productId).pipe(
          switchMap((res) =>
            of(
              res.isSuccessed
                ? loadWishList()
                : loadWishListFailure({ error: res.message })
            )
          ),
          catchError((error) => of(loadWishListFailure({ error })))
        )
      )
    )
  );
  
  removeProductFromWishlist$ = createEffect(() =>
    this.actions$.pipe(
      ofType(RemoveFromWishList),
      mergeMap(({ productId }) =>
        this.wishlistService.removeFromWishList(productId).pipe(
          switchMap((res) =>
            of(
              res.isSuccessed
                ? loadWishList()
                : loadWishListFailure({ error: res.message })
            )
          ),
          catchError((error) => of(loadWishListFailure({ error })))
        )
      )
    )
  );
}
