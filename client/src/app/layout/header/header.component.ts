import { Component } from '@angular/core';
import { Observable } from 'rxjs';
import { CategoryResDto } from '../../core/Models/catalog';
import { Store } from '@ngrx/store';
import { AppState } from '../../redux/store';
import { selectCategories } from '../../redux/catalog/catalog.selector';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrl: './header.component.css'
})
export class HeaderComponent {
  categories:string[]=[
    'TV & Video',
    'Audio & Home Theatre',
    'Mobile',
    'Computers',
    'Camera & Photo',
    'Wearable Technology'
  ]

  categories$:Observable<CategoryResDto[]>;
  constructor(private store:Store<AppState>){
    this.categories$ = this.store.select(selectCategories)
  }
}
