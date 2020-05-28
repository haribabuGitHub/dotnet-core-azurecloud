import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule, MatIconModule, MatRadioButton, MatRadioModule } from '@angular/material';

import { CheckboxModule, TextinputModule, DropdownModule, LookupModule, RadioModule } from 'assureclaims-common';
import { ThemeService} from 'dxc-ngx-cdk';

import { UtilitiesRoutingModule } from './utilities-routing.module';
import { UtilitiesComponent } from './utilities.component';
import { ListComponent } from '../utilities/list/list.component';
import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import { ReactiveFormsModule } from '@angular/forms';



@NgModule({
  declarations: [UtilitiesComponent, GeneralsystemparameterComponent, ListComponent],
  imports: [
    CommonModule,
    MatTabsModule,
    MatIconModule,
    MatRadioModule,
    UtilitiesRoutingModule,
    CheckboxModule,
    TextinputModule,
    DropdownModule,
    LookupModule,
    RadioModule,
    ReactiveFormsModule
  ],
  providers: [{ provide: 'ThemeService', useClass: ThemeService }],
})
export class UtilitiesModule { }
