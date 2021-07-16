import { NgxMarkjsModule } from 'ngx-markjs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CodeRelationshipComponent } from './coderelationship.component';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatTabsModule } from '@angular/material/tabs';
import { DxcSelectModule, DxcLabelModule, DxcToolbarModule, DxcSubHeadingModule, DxcModalFormModule } from '@dxc-technology/halstack-angular';
import { CodeRelationshipRoutes } from './coderelationship.routing';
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
    CodeRelationshipRoutes,
    DxcSelectModule,
    DxcLabelModule,
    DxcSubHeadingModule,
    DxcToolbarModule,
    DxcModalFormModule
  ],
  declarations: [CodeRelationshipComponent]
})
export class CoderelationshipModule { }
