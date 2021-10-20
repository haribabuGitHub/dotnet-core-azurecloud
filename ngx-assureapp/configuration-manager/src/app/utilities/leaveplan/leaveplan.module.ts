import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { LeavePlanRoutingModule } from './leaveplan-routing.module';
import { LeavePlanComponent } from './leaveplan.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatTooltipModule } from '@angular/material/tooltip';
import {
  DxcButtonModule, DxcSelectModule,
  DxcLabelModule, DxcResourceModule,DxcModalFormModule
  
}from '@dxc-technology/halstack-angular';
@NgModule({
  declarations: [LeavePlanComponent],  
  imports: [
    CommonModule,
    LeavePlanRoutingModule,    
    CommonModule,
    FormsModule,
    MatIconModule,
    ReactiveFormsModule,
    DxcResourceModule,
    DxcButtonModule, 
    DxcSelectModule,
    DxcLabelModule,
    DxcModalFormModule,
    MatTooltipModule,
    MatButtonModule
    
    
  ]
})
export class LeavePlanModule { }
