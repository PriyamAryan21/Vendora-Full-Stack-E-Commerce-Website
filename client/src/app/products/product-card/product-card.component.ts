import { Component, Inject, Input } from '@angular/core';
import { ProductResDto } from '../../core/Models/catalog';
import { BASE_IMAGE_API } from '../../core/token/baseUrl.token';

@Component({
  selector: 'app-product-card',
  templateUrl: './product-card.component.html',
  styleUrl: './product-card.component.css'
})
export class ProductCardComponent {
  constructor(@Inject(BASE_IMAGE_API) public imageUrl: string){}
  @Input() product!:ProductResDto;
}
