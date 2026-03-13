import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { WishlistItem } from '../Models/wishlist';
import { ResponseDto } from '../Models/response';

@Injectable({
  providedIn: 'root'
})
export class WishlistService {

  constructor(private http:HttpClient) { }

  getWishList(){
    return this.http.get<WishlistItem[]>('Wishlist/1')
  }
  addToWishList(productId:number){
    return this.http.post<ResponseDto<null>>('Wishlist/Add', {userId:1, productId});
  }
  removeFromWishList(productId:number){
    return this.http.delete<ResponseDto<null>>(`Wishlist/Remove/1/${productId}`);
  }
}
