import { ButtonModule } from './../button/button.module';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule, MatAutocompleteModule, MatOptionModule, MatChipsModule, MatIconModule, MatFormFieldModule } from '@angular/material';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { GridModule } from '../grid/grid.module';
import { LookupService } from '../../services/lookup/lookup.service';
import { BaselookupComponent } from './baselookup/baselookup.component';
import { CodeLookupComponent } from './codelookup/codelookup.component';
import { DXCDialogModule } from 'dxc-ngx-cdk';
import { UserLookupComponent } from './userlookup/userlookup.component';

@NgModule({
  declarations: [CodeLookupComponent, UserLookupComponent, BaselookupComponent],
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
    ButtonModule,
    MatTabsModule
  ],
  exports: [CodeLookupComponent, UserLookupComponent],
  providers: [LookupService]
})
export class LookupModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: LookupModule
    };
  }
}
