import { NgxMarkjsModule } from 'ngx-markjs';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DiaryutilitiesComponent } from './diaryutilities.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { DiaryUtilitiesRoutes } from './diaryutilities.routing';
import {
  DxcButtonModule, DxcCheckboxModule, DxcDateModule,  DxcResourceModule,
  DxcLabelModule, DxcSearchModule,DxcSelectModule,
  DxcToolbarModule, DxcDropdownModule, DxcSubHeadingModule, DxcModalFormModule
} from '@dxc-technology/halstack-angular';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule } from '@angular/material/button';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatFormFieldModule } from '@angular/material/form-field';


@NgModule({
  declarations: [DiaryutilitiesComponent],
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
    MatFormFieldModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcModalFormModule,
    DxcCheckboxModule,
    DiaryUtilitiesRoutes,
    DxcSubHeadingModule,
    DxcLabelModule,
    DxcDropdownModule,
    DxcDateModule,
    DxcButtonModule,
    DxcSelectModule
  ]
})
export class DiaryutilitiesModule {}
