import { OccurenceparameterComponent } from './occurenceparameter.component';
import { OccurenceParameterRoutes } from './occurenceparameter.routing';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import {
   DxcLabelModule, DxcListModule, DxcLookupModule,
    DxcModalFormModule, DxcResourceModule, DxcSearchModule,
    DxcInputTextModule,DxcToolbarModule
} from '@dxc-technology/halstack-angular';

import { FacilityInfoSectionComponent } from './facility-info-section/facility-info-section.component';
import { EventConfigSectionComponent } from './event-config-section/event-config-section.component'
@NgModule({
  imports: [
    CommonModule,
    OccurenceParameterRoutes,
    FormsModule,
    ReactiveFormsModule,
    NgxMarkjsModule,
    DxcModalFormModule,
    DxcResourceModule,
    DxcToolbarModule,
    DxcSearchModule,
    DxcLabelModule,
    DxcInputTextModule,
    DxcListModule,
    DxcLookupModule
  ],
  declarations: [OccurenceparameterComponent,FacilityInfoSectionComponent, EventConfigSectionComponent]
})
export class OccurenceparameterModule { }
