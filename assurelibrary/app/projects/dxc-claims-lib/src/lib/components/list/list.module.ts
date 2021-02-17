import { ScrollService } from './../../services/scroll.service';
import { RouterModule } from '@angular/router';
import { MatIconModule } from '@angular/material';
import { SortModule } from './../../directives/pipes/sort/sort.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ListComponent } from './list.component';
@NgModule({
  declarations: [ListComponent],
  imports: [
    CommonModule,
    RouterModule,
    MatIconModule,
    SortModule
  ],
  providers:[ScrollService],
  exports: [ListComponent]
})
export class ListModule {
  static forRoot() {
    return {
      ngModule: ListModule
    };
  }
}
