import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DxcAccordionModule } from 'dxc-ngx-cdk';
import { AccordionComponent } from './accordion.component';



@NgModule({
  declarations: [AccordionComponent],
  imports: [
    CommonModule,
    DxcAccordionModule
  ],
  exports: [AccordionComponent]
})
export class AccordionModule {
  static forRoot() {
    return {
      ngModule: AccordionModule
    };
  }
}
