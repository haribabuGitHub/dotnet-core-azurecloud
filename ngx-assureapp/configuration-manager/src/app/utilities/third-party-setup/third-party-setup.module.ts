
import { ThirdPartySetupRoutingModule } from './third-party-setup-routing.module';
import { InterfaceCodeMappingComponent } from './interface-code-mapping/interface-code-mapping.component';
import { ProcesscodemappingsComponent } from './processcodemappings/processcodemappings.component';
import { ThirdpartysetupComponent } from './thirdpartysetup/thirdpartysetup.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  DxcButtonModule, DxcDateModule, DxcDialogModule, DxcInputTextModule,
  DxcLabelModule, DxcListModule, DxcModalFormModule, DxcSearchModule, DxcSelectModule,
  DxcToolbarModule, DxcResourceModule, DxcDropdownModule, DxcListSearchModule,  DxcCrudTableModule
} from '@dxc-technology/halstack-angular';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatFormFieldModule } from '@angular/material/form-field';


@NgModule({
  declarations: [InterfaceCodeMappingComponent, ProcesscodemappingsComponent, ThirdpartysetupComponent],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatTooltipModule,
    MatTabsModule,
    MatFormFieldModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcModalFormModule,
    DxcDialogModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcSelectModule,
    DxcDropdownModule,
    DxcInputTextModule,
    DxcDateModule,
    DxcButtonModule,
    DxcCrudTableModule,
    ThirdPartySetupRoutingModule
  ]
})
export class ThirdPartySetupModule { }
