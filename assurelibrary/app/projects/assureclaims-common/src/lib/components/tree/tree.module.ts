import { TreeComponent } from './tree.component';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';



@NgModule({
  declarations: [TreeComponent],
  imports: [
    CommonModule
  ],
  exports: [TreeComponent]
})
export class TreeModule {
    static forRoot() {
      return {
        ngModule: TreeModule
      };
    }
}
