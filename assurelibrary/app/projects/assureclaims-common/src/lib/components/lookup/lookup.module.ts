import { ButtonModule } from './../button/button.module';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatAutocompleteModule, MatOptionModule, MatChipsModule, MatIconModule, MatFormFieldModule } from '@angular/material';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { GridModule } from '../grid/grid.module';

import { LookupService } from '../../services/lookup/lookup.service';

import { BaselookupComponent } from './baselookup/baselookup.component';
import { CodeLookupComponent } from './codelookup/codelookup.component';
import {
  DXCDialogModule
} from 'dxc-ngx-cdk';

@NgModule({
  declarations: [CodeLookupComponent, BaselookupComponent],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatAutocompleteModule,
    MatOptionModule,
    MatChipsModule,
    MatIconModule,
    MatFormFieldModule,
    GridModule,
    DXCDialogModule,
    ButtonModule
  ],
  exports: [CodeLookupComponent],
  providers: [LookupService]
})
export class LookupModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: LookupModule
    };
  }
}
