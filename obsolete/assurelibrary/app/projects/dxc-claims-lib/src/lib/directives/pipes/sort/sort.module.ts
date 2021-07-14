import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SortByPipe } from './sort.pipe';

@NgModule({
  imports: [
    CommonModule
  ],
  declarations: [SortByPipe],
  exports: [SortByPipe]
})
export class SortModule {
  static forRoot() {
    return {
      ngModule: SortModule
    };
  }
}
