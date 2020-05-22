import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RadioComponent } from './radio.component';
import { DxcRadioModule } from 'dxc-ngx-cdk';



@NgModule({
  declarations: [RadioComponent],
  imports: [
    CommonModule,
    DxcRadioModule
  ]
  , exports: [RadioComponent]
})
export class RadioModule {
}
