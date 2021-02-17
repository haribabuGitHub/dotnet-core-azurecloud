import { ReactiveFormsModule } from '@angular/forms';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ModalFormComponent } from './modal-form.component';

@NgModule({
  imports: [
    CommonModule,
    ReactiveFormsModule
  ],
  declarations: [ModalFormComponent],
  exports: [ModalFormComponent]
})
export class ModalFormModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: ModalFormModule
    };
  }
 }
