import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LabelComponent } from './label.component';
import { MatTooltipModule, MatIconModule } from '@angular/material';

@NgModule({
  declarations: [LabelComponent],
  imports: [
    CommonModule,
    MatTooltipModule,
    MatIconModule
  ],
  exports: [LabelComponent]
})
export class LabelModule {
  static forRoot() {
    return {
      ngModule: LabelModule
    };
  }
}
