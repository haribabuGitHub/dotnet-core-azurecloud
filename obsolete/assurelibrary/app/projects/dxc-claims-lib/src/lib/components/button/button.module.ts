import { MatIconModule, MatTooltipModule } from '@angular/material';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ButtonComponent } from './button.component';



@NgModule({
  declarations: [ButtonComponent],
  imports: [
    CommonModule,
    MatTooltipModule,
    MatIconModule
  ],
  exports: [ButtonComponent]

})
export class ButtonModule {
    static forRoot() {
      return {
        ngModule: ButtonModule
      };
    }
}
