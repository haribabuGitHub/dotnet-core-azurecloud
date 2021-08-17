import {
  NgxMarkjsModule
} from 'ngx-markjs';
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
  DxcDialogModule,
  DxcLabelModule,
  DxcModalFormModule,
  DxcListSearchModule,
  DxcLookupModule,
  DxcListModule,
  DxcResourceModule,
  DxcSearchModule,
  DxcToolbarModule,
  DxcSubHeadingModule
} from '@dxc-technology/halstack-angular';
import {
  ClaimtypeChangeoptionRoutes
} from './claimtype-changeoption.routing';
@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSubHeadingModule,
    DxcSearchModule,
    DxcResourceModule,
    ClaimtypeChangeoptionRoutes,
    DxcModalFormModule,
    DxcDialogModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcButtonModule,
    DxcLookupModule,
    DxcCrudTableModule,
    DxcPageErrorsModule,
  ],
  declarations: [ClaimtypeChangeoptionComponent]
})
export class ClaimtypeChangeoptionModule {}
