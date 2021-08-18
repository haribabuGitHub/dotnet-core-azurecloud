import {
  FormsModule,
  ReactiveFormsModule
} from '@angular/forms';
import {
  NgModule
} from '@angular/core';
import {
  CommonModule
} from '@angular/common';
import {
  ClaimtypeChangeoptionComponent
} from './claimtype-changeoption.component';
import {
  DxcPageErrorsModule,
  DxcButtonModule,
  DxcCrudTableModule,
  DxcLabelModule,
  DxcModalFormModule,
  DxcLookupModule,
  DxcResourceModule,
} from '@dxc-technology/halstack-angular';
import {
  ClaimtypeChangeoptionRoutes
} from './claimtype-changeoption.routing';
@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    DxcResourceModule,
    ClaimtypeChangeoptionRoutes,
    DxcModalFormModule,
    DxcLabelModule,
    DxcButtonModule,
    DxcLookupModule,
    DxcCrudTableModule,
    DxcPageErrorsModule,
  ],
  declarations: [ClaimtypeChangeoptionComponent]
})
export class ClaimtypeChangeoptionModule {}
