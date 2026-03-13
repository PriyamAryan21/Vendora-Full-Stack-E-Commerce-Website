import { Component, Inject, Input } from '@angular/core';
import { ProductResDto } from '../../core/Models/catalog';
import { BASE_IMAGE_API } from '../../core/token/baseUrl.token';
import { Store } from '@ngrx/store';
import { AppState } from '../../redux/store';
import { AddToWishList } from '../../redux/wishlist/wishlist.action';

@Component({
  selector: 'app-product-card',
  templateUrl: './product-card.component.html',
  styleUrl: './product-card.component.css'
})
export class ProductCardComponent {
  constructor(@Inject(BASE_IMAGE_API) public imageUrl: string,
  private store: Store<AppState>
){}
  @Input() product!:ProductResDto;

  addToWishlist(productId:number){
    this.store.dispatch(AddToWishList({productId}));
  }
}
