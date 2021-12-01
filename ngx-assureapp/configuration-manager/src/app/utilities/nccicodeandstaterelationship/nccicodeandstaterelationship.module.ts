import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {
  DxcButtonModule, DxcCheckboxModule, DxcCrudTableModule,
  DxcDateModule, DxcSelectModule, DxcLookupModule,
  DxcModalFormModule, DxcResourceModule, DxcLabelModule,
} from '@dxc-technology/halstack-angular';
import { NccicodeandstaterelationshipComponent } from './nccicodeandstaterelationship.component';
import { NcciAndStateRelatioRoutes } from './nccicodeandstaterelationship-routing.module';
import { NcciAndStateRelationshipService } from './helper.service';



@NgModule({
  declarations: [NccicodeandstaterelationshipComponent],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    DxcResourceModule,
    DxcModalFormModule,
    DxcCheckboxModule,
    DxcCrudTableModule,
    DxcLookupModule,
    DxcSelectModule,
    DxcDateModule,
    DxcButtonModule,
    DxcLabelModule,
    NcciAndStateRelatioRoutes
  ],
  providers: [NcciAndStateRelationshipService],
})
export class NccicodeandstaterelationshipModule { }
