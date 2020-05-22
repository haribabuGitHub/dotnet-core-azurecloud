import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CheckboxComponent } from './checkbox.component';
import { DxcCheckboxModule } from 'dxc-ngx-cdk';


@NgModule({
  declarations: [CheckboxComponent],
  imports: [
    CommonModule,
    DxcCheckboxModule
  ],
  exports: [CheckboxComponent]
})
export class CheckboxModule {
    static forRoot() {
      return {
        ngModule: CheckboxModule
      };
    }
}
