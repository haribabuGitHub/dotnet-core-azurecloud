import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import {
  DxcButtonModule, DxcCheckboxModule, DxcCrudTableModule,
  DxcDateModule, DxcDialogModule, DxcDropdownModule,
  DxcLabelModule, DxcListModule, DxcListSearchModule, DxcLookupModule,
  DxcModalFormModule, DxcResourceModule, DxcSearchModule,
  DxcInputTextModule,
  DxcToolbarModule
} from '@dxc-technology/halstack-angular';
import { ClientinformationsetupComponent } from './clientinformationsetup.component';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule } from '@angular/material/button';
import { ClientInformationSetupRoutes } from './clientinformationsetup.routing';
import { ClientInformationSetupService } from './helper.service';
import { ClientInformationComponent } from './client-information/client-information.component';
import { ContactInformationComponent } from './contact-information/contact-information.component';
import { MmseaMedicareComponent } from './mmsea-medicare/mmsea-medicare.component';
import { ValidatorModule } from '../../shared/validator/validator.module';
@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcModalFormModule,
    DxcCheckboxModule,
    DxcDialogModule,
    DxcCrudTableModule,
    DxcLookupModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcDropdownModule,
    DxcInputTextModule,
    DxcDateModule,
    DxcButtonModule,
    ValidatorModule,
    ClientInformationSetupRoutes
  ],
  providers: [ClientInformationSetupService],
  declarations: [ClientinformationsetupComponent, ClientInformationComponent, ContactInformationComponent, MmseaMedicareComponent]
})
export class ClientinformationsetupModule { }
