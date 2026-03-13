import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RatingComponent } from './components/rating/rating.component';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTableModule } from '@angular/material/table';
import { MatBadgeModule } from '@angular/material/badge';
import { MatSnackBarModule } from '@angular/material/snack-bar'
import { RouterModule } from '@angular/router';



@NgModule({
  declarations: [
    RatingComponent
  ],
  imports: [
    RouterModule,
    CommonModule,
    MatIconModule,
    MatTableModule,
    MatButtonModule,
    MatCheckboxModule,
    MatBadgeModule,
    MatSnackBarModule
  ],
  exports:[
    RatingComponent,
    CommonModule,
    MatIconModule,
    MatTableModule,
    MatButtonModule,
    MatCheckboxModule,
    MatBadgeModule,
    MatSnackBarModule
  ]
})
export class SharedModule { }
