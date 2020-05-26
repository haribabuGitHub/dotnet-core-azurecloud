import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DropdownComponent } from './dropdown.component';

import { DXCDropdownModule } from 'dxc-ngx-cdk';

@NgModule({
  declarations: [DropdownComponent],
  imports: [
    CommonModule,
    DXCDropdownModule
  ],
  exports: [DropdownComponent]
})
export class DropdownModule {
  static forRoot() {
    return {
      ngModule: DropdownModule
    };
  }

}
