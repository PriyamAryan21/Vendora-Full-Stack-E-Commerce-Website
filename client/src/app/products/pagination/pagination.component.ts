import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.css'
})
export class PaginationComponent {
  @Input() pageItems!:number;
  @Input() currentPage!:number;
  @Input() pageSize!:number;

  @Output() pageChange = new EventEmitter<number>();

  get totalPages(){
    return Math.ceil(this.pageItems/this.pageSize);
  }

  getPaginationArray():number[]{
    var pages=[];
    if(this.totalPages<5){
      for(let i = 0;i< this.totalPages;i++){
        pages.push(i);
      }
    }
    else if(this.currentPage<=3){
      pages.push(0,1,2,3,-1,this.totalPages-1)
    }else if(this.currentPage>=this.totalPages-3){
      pages.push(0,-1,this.totalPages-4, this.totalPages-3, this.totalPages-2, this.totalPages-1);
    }else{
      pages.push(-1, this.currentPage-1,this.currentPage, this.currentPage+1,-1);
    }
    return pages;
  }

  onPageChange(pageIndex:number){
    if(pageIndex>=0 && pageIndex<this.totalPages){
      this.currentPage=pageIndex;
      this.pageChange.emit(pageIndex);
    }
  }
}