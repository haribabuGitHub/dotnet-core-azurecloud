import { FormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DropdownComponent } from './dropdown.component';
import { DXCSelectModule } from 'dxc-ngx-cdk';

import { MatLabel, MatFormField, MatSelectModule, MatFormFieldModule } from '@angular/material';

@NgModule({
  declarations: [DropdownComponent],
  imports: [
    CommonModule,
    MatSelectModule,
    MatFormFieldModule,
    FormsModule,
    DXCSelectModule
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
