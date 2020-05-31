import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule, MatIconModule, MatRadioButton, MatRadioModule } from '@angular/material';

import { CheckboxModule, TextinputModule, DropdownModule, LookupModule,
  RadioModule, GridModule } from 'assureclaims-common';
import { ThemeService} from 'dxc-ngx-cdk';

import { UtilitiesRoutingModule } from './utilities-routing.module';
import { UtilitiesComponent } from './utilities.component';
import { ListComponent } from '../utilities/list/list.component';
import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import { ReactiveFormsModule } from '@angular/forms';
import { ExampleComponent } from './example/example.component';



@NgModule({
  declarations: [UtilitiesComponent, GeneralsystemparameterComponent, ListComponent, ExampleComponent],
  imports: [
    CommonModule,
    HttpClientModule,
    MatTabsModule,
    MatIconModule,
    MatRadioModule,
    UtilitiesRoutingModule,
    CheckboxModule,
    TextinputModule,
    DropdownModule,
    LookupModule,
    RadioModule,
    GridModule,
    ReactiveFormsModule
  ],
  providers: [{ provide: 'ThemeService', useClass: ThemeService }],
})
export class UtilitiesModule { }
