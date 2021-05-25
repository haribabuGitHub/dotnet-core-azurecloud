
import { ThirdPartySetupRoutingModule } from './third-party-setup-routing.module';
import { InterfaceCodeMappingComponent } from './interface-code-mapping/interface-code-mapping.component';
import { ProcesscodemappingsComponent } from './processcodemappings/processcodemappings.component';
import { ThirdpartysetupComponent } from './thirdpartysetup/thirdpartysetup.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ButtonModule, DatepickerModule, DialogModule, TextinputModule,
  LabelModule, ListModule, ModalFormModule, SearchModule,
  ToolbarModule, ResourceModule, DropdownModule, ListSearchModule,  CrudTableModule
} from 'dxc-claims-lib';
import { MatCardModule, MatIconModule, MatTabsModule,  MatSidenavModule,  MatListModule, MatTooltipModule,  MatFormFieldModule } 
from '@angular/material';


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
    ToolbarModule,
    ListModule,
    SearchModule,
    ResourceModule,
    ModalFormModule,
    DialogModule,
    ListSearchModule,
    LabelModule,
    DropdownModule,
    TextinputModule,
    DatepickerModule,
    ButtonModule,
    CrudTableModule,
    ThirdPartySetupRoutingModule
  ]
})
export class ThirdPartySetupModule { }
