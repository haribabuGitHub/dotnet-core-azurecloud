import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import {
  DxcButtonModule, DxcCheckboxModule, DxcCrudTableModule,
  DxcDateModule, DxcDialogModule, DxcSelectModule,
  DxcLabelModule, DxcListModule, DxcListSearchModule, DxcLookupModule,
  DxcModalFormModule, DxcResourceModule, DxcSearchModule,
  DxcTextareaModule,
   DxcInputTextModule,
   DxcToolbarModule,DxcSubHeadingModule
} from '@dxc-technology/halstack-angular';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule } from '@angular/material/button';
import { LocalizationService } from './helper.service';
import { LocalizationSetupRoutes } from './localization.routing';
import { LocalizationComponent } from './localization.component';
import { GlobalMessageSectionComponent } from './global-message-section/global-message-section.component';
import { GlobalizationSettingSectionComponent } from './globalization-setting-section/globalization-setting-section.component';
import { LocalMessageSectionComponent } from './local-message-section/local-message-section.component';
import { MenuItemSectionComponent } from './menu-item-section/menu-item-section.component';
import { RegionalSettingSectionComponent } from './regional-setting-section/regional-setting-section.component';
import { SearchMessageSectionComponent } from './search-message-section/search-message-section.component';
import { SchedulerMessageSectionComponent } from './scheduler-message-section/scheduler-message-section.component';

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
    DxcTextareaModule ,
    DxcResourceModule,
    DxcModalFormModule,
    DxcCheckboxModule,
    DxcDialogModule,
    DxcCrudTableModule,
    DxcLookupModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcSelectModule,
    DxcInputTextModule,
    DxcDateModule,
    DxcButtonModule,
    DxcSubHeadingModule,
    LocalizationSetupRoutes
  ],
  providers: [LocalizationService],
  declarations: [LocalizationComponent,GlobalMessageSectionComponent,GlobalizationSettingSectionComponent,LocalMessageSectionComponent,MenuItemSectionComponent,RegionalSettingSectionComponent,SearchMessageSectionComponent,SchedulerMessageSectionComponent]
})
export class LocalizationModule { }
