import { DialogModule } from './../dialog/dialog.module';
import { LabelModule } from './../label/label.module';
import { TextinputModule } from './../textinput/textinput.module';
import { DropdownModule } from './../dropdown/dropdown.module';
import { CheckboxModule } from './../checkbox/checkbox.module';
import { TreeModule } from './../tree/tree.module';
import { ButtonModule } from './../button/button.module';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule, MatAutocompleteModule, MatOptionModule, MatChipsModule, MatIconModule, MatFormFieldModule, MatSidenavModule, MatTooltipModule } from '@angular/material';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { GridModule } from '../grid/grid.module';
import { CellrenderComponent } from '../grid/cellrender/cellrender.component';
import { SimplecellclickComponent } from '../grid/simplecellclickrenderer/simplecellclick.component';
import { LookupService } from '../../services/lookup/lookup.service';
import { BaselookupComponent } from './baselookup/baselookup.component';
import { CodeLookupComponent } from './codelookup/codelookup.component';
import { CrudLookupComponent } from './crudlookup/crudlookup.component';
import { DXCDialogModule } from 'dxc-ngx-cdk';
import { UserLookupComponent } from './userlookup/userlookup.component';
import { OrghlookupComponent } from './orghlookup/orghlookup.component';
import { OrghlookupSearchComponent } from './orghlookup/orghlookup-search/orghlookup-search.component';

@NgModule({
  declarations: [CodeLookupComponent, CrudLookupComponent, BaselookupComponent, OrghlookupComponent, OrghlookupSearchComponent,
     UserLookupComponent],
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
    MatTabsModule,
    DXCDialogModule,
    ButtonModule,
    TreeModule,
    DialogModule,
    CheckboxModule,
    DropdownModule,
    TextinputModule,
    LabelModule,
    MatTabsModule,
    MatSidenavModule,
    MatTooltipModule
  ],
  exports: [CodeLookupComponent, CrudLookupComponent, UserLookupComponent, OrghlookupComponent],
  providers: [LookupService],
  entryComponents: [
    CellrenderComponent,
    SimplecellclickComponent
  ]
})
export class LookupModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: LookupModule
    };
  }
}
