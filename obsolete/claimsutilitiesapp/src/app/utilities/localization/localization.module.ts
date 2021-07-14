import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import {
  ButtonModule, CheckboxModule, CrudTableModule,
  DatepickerModule, DialogModule, DropdownModule,
  LabelModule, ListModule, ListSearchModule, LookupModule,
  ModalFormModule, ResourceModule, SearchModule,
  TextareaModule,
   TextinputModule,
   ToolbarModule,SubHeadingModule
} from 'dxc-claims-lib';
import { MatCardModule, MatIconModule, MatTabsModule, MatSidenavModule, MatListModule, MatTooltipModule, MatButtonModule } from '@angular/material';
import { LocalizationService } from './helper.service';
import { LocalizationSetupRoutes } from './localization.routing';
import { LocalizationComponent } from './localization.component';
import { GlobalMessageSectionComponent } from './global-message-section/global-message-section.component';
import { GlobalizationSettingSectionComponent } from './globalization-setting-section/globalization-setting-section.component';
import { LocalMessageSectionComponent } from './local-message-section/local-message-section.component';
import { MenuItemSectionComponent } from './menu-item-section/menu-item-section.component';
import { RegionalSettingSectionComponent } from './regional-setting-section/regional-setting-section.component';
import { SearchMessageSectionComponent } from './search-message-section/search-message-section.component';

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
    ToolbarModule,
    ListModule,
    SearchModule,
    TextareaModule ,
    ResourceModule,
    ModalFormModule,
    CheckboxModule,
    DialogModule,
    CrudTableModule,
    LookupModule,
    ListSearchModule,
    LabelModule,
    DropdownModule,
    TextinputModule,
    DatepickerModule,
    ButtonModule,
    SubHeadingModule,
    LocalizationSetupRoutes
  ],
  providers: [LocalizationService],
  declarations: [LocalizationComponent,GlobalMessageSectionComponent,GlobalizationSettingSectionComponent,LocalMessageSectionComponent,MenuItemSectionComponent,RegionalSettingSectionComponent,SearchMessageSectionComponent]
})
export class LocalizationModule { }
