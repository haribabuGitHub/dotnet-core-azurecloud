import { OrgTreeComponent } from './org-tree.component';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';



@NgModule({
  declarations: [OrgTreeComponent],
  imports: [
    CommonModule
  ],
  exports: [OrgTreeComponent]
})
export class OrgTreeModule {
    static forRoot() {
      return {
        ngModule: OrgTreeModule
      };
    }
}
