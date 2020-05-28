import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RadioComponent } from './radio.component';
import { DxcRadioModule } from 'dxc-ngx-cdk';
import { MatRadioModule } from '@angular/material';



@NgModule({
  declarations: [RadioComponent],
  imports: [
    CommonModule,
    MatRadioModule
  ]
  , exports: [RadioComponent]
})
export class RadioModule {
  static forRoot() {
    return {
      ngModule: RadioModule,
    };
  }
}
