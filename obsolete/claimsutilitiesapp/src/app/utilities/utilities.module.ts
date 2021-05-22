import { ShowErrorsModule } from 'dxc-claims-lib';
import {
  SizeDetectorModule, ResizeService, ConfirmationDialogModule, AssurespinnerModule, TextEditorModule,
  ListModule,
  ModalFormModule,
  SubHeadingModule,
  ActivationCodeModule
} from 'dxc-claims-lib';

import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  MatTabsModule, MatIconModule, MatRadioButton,
  MatRadioModule, MatProgressSpinnerModule, MatButtonModule,
  MatCardModule, MatTooltipModule, MatDialogModule, MatSlideToggleModule
} from '@angular/material';
import { NgxMatTimepickerModule } from '@angular-material-components/datetime-picker';

import {
  CheckboxModule, TextinputModule, DropdownModule, LookupModule,
  RadioModule, GridModule, DialogModule, LabelModule, PasswordModule,
  ButtonModule, NumberModule, TimepickerModule, CrudTableModule,
  ToolbarModule, DatepickerModule, ResourceModule,
  SortModule, SearchModule
} from 'dxc-claims-lib';
import { ThemeService } from 'dxc-ngx-cdk';
import { UtilitiesRoutingModule } from './utilities-routing.module';
import { UtilitiesComponent } from './utilities.component';
import {ThemesModule} from '../themes/themes.module';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';

@NgModule({
  declarations: [
    UtilitiesComponent
  ],
  imports: [
    ThemesModule,
    MatSlideToggleModule,
    CommonModule,
    ActivationCodeModule,
    ShowErrorsModule,
    MatDialogModule,
    SizeDetectorModule,
    SortModule,
    SearchModule,
    HttpClientModule,
    NgxMarkjsModule,
    MatButtonModule,
    MatTabsModule,
    MatTooltipModule,
    MatIconModule,
    MatRadioModule,
    NgxMatTimepickerModule,
    MatProgressSpinnerModule,
    UtilitiesRoutingModule,
    CheckboxModule,
    ConfirmationDialogModule,
    TextinputModule,
    DropdownModule,
    LookupModule,
    RadioModule,
    GridModule,
    CrudTableModule,
    ListModule,
    SubHeadingModule,
    ModalFormModule,
    ToolbarModule,
    DialogModule,
    ReactiveFormsModule,
    FormsModule,
    LabelModule,
    PasswordModule,
    ButtonModule,
    NumberModule,
    TimepickerModule,
    MatCardModule,
    DatepickerModule,
    ResourceModule,
    TextEditorModule
  ],
  providers: [{
    provide: 'ThemeService', useClass:
      ThemeService
  }, ResizeService],
})
export class UtilitiesModule { }
