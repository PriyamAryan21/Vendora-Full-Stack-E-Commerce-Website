import { Component, Inject, OnInit } from '@angular/core';
import { WishlistService } from '../core/Services/wishlist.service';
import { BASE_IMAGE_API } from '../core/token/baseUrl.token';
import { Store } from '@ngrx/store';
import { AppState } from '../redux/store';
import { Observable } from 'rxjs';
import { WishlistItem } from '../core/Models/wishlist';
import { selectWishlistItems, selectWishlistLoading } from '../redux/wishlist/wishlist.selector';
import { loadWishList, RemoveFromWishList } from '../redux/wishlist/wishlist.action';
import { SharedModule } from '../shared/shared.module';

@Component({
  standalone:true,
  selector: 'app-wishlist',
  templateUrl: './wishlist.component.html',
  styleUrl: './wishlist.component.css',
  imports:[SharedModule]
})
export class WishlistComponent implements OnInit{
  wishlistItems$ : Observable<WishlistItem[]>;
  loading$: Observable<boolean>;
  constructor(
    private service:WishlistService,
    @Inject(BASE_IMAGE_API) public imageUrl:string,
    private store:Store<AppState>
  ){
    this.wishlistItems$ = this.store.select(selectWishlistItems);
    this.loading$ = this.store.select(selectWishlistLoading);
  }
  ngOnInit(): void {
    this.store.dispatch(loadWishList());

  }
  addToCart(productId:number){
    //logic
  }

  removeItem(productId:number){
    this.store.dispatch(RemoveFromWishList({productId}));
  }

}
