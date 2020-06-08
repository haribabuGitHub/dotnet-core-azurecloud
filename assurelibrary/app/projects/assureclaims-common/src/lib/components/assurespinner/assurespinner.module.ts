import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssurespinnerComponent } from './assurespinner.component';
import { DxcSpinnerModule } from 'dxc-ngx-cdk';



@NgModule({
  declarations: [AssurespinnerComponent],
  imports: [
    CommonModule,
    DxcSpinnerModule
  ],
  exports: [AssurespinnerComponent]
})
export class AssurespinnerModule {
  static forRoot() {
    return {
      ngModule: AssurespinnerModule,
    };
  }
}
