import { ModuleWithProviders, NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgxMarkjsModule } from 'ngx-markjs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatTabsModule } from '@angular/material/tabs';
import { MatCardModule } from '@angular/material/card';
import { MatStepperModule } from '@angular/material/stepper';
import { MAT_FORM_FIELD_DEFAULT_OPTIONS } from '@angular/material/form-field';
import { MatGridListModule } from '@angular/material/grid-list';
import { MatMenuModule } from '@angular/material/menu';
import { MatSelectModule } from '@angular/material/select';
import { MatSliderModule } from '@angular/material/slider';
import { LayoutModule } from '@angular/cdk/layout';
import { ChartsModule } from 'ng2-charts';
import { MatFormFieldModule } from '@angular/material/form-field';
import {
  DxcAccordionModule, DxcButtonModule, DxcCheckboxModule, DxcChipModule, DxcSubHeadingModule,
  DxcDateModule, DxcDialogModule, DxcSelectModule,
  DxcLabelModule, DxcResourceModule, DxcSearchModule, DxcTextEditorModule, DxcListSearchModule,
  DxcInputTextModule, DxcChartModule, DxcTextareaModule, DxcStatusPanelModule, LoaderService,
  DxcToolbarModule, DxcModalFormModule, DxcListModule, DxcLookupModule, DxcNumberModule, DxcTimeModule, DxcCrudTableModule, DxcSwitchModule,
  DxcGridModule, DxcToggleGroupModule, DxcPageErrorsModule, DxcCronEditorModule
} from '@dxc-technology/halstack-angular';

import { TaskManagerRoutingModule } from './task-manager.routing';
import { TaskManagerComponent } from './task-manager.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { SchedulerComponent } from './scheduler/scheduler.component';
import { JobsComponent } from './jobs/jobs.component';
import { ParametersControlsComponent } from './parameters-controls/parameters-controls.component';

import { RenderEngineComponent } from './../../shared/render-engine/render-engine.component';
import { FieldRendererComponent } from './../../shared/render-engine/field-renderer/field-renderer.component';
import { TabLayoutComponent } from './../../shared/render-engine/tab-layout/tab-layout.component';
import { AccordionLayoutComponent } from './../../shared/render-engine/accordion-layout/accordion-layout.component';
import { RenderEngineService } from '../../shared/services/render-engine.service';
import { ControlCssPipe } from '../../shared/pipe/control-css.pipe';
import { GroupNamePipe } from '../../shared/pipe/group-name.pipe';
import { TaskManagerHelperService } from './helper.service';


@NgModule({
  declarations: [
    TaskManagerComponent, 
    DashboardComponent, 
    SchedulerComponent, 
    JobsComponent, 
    ParametersControlsComponent,
    RenderEngineComponent, 
    FieldRendererComponent, 
    TabLayoutComponent, 
    AccordionLayoutComponent,
    ControlCssPipe,
    GroupNamePipe
  ],
  imports: [
    CommonModule,
    TaskManagerRoutingModule,
    NgxMarkjsModule,
    ChartsModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    MatCardModule,
    DxcChipModule,
    DxcButtonModule,
    DxcCheckboxModule,
    DxcDateModule,
    DxcDialogModule,
    DxcSelectModule,
    DxcLabelModule,
    DxcResourceModule,
    DxcSearchModule,
    DxcTextEditorModule,
    DxcListSearchModule,
    DxcInputTextModule,
    DxcToolbarModule,
    DxcModalFormModule,
    DxcListModule,
    DxcLookupModule,
    DxcNumberModule,
    DxcTimeModule,
    DxcCrudTableModule,
    DxcChartModule,
    DxcSubHeadingModule,
    DxcGridModule,
    DxcTextareaModule,
    DxcStatusPanelModule,
    MatStepperModule,
    FormsModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    LayoutModule,
    MatGridListModule,
    MatMenuModule,
    MatSelectModule,
    MatSliderModule,
    DxcToggleGroupModule,
    DxcPageErrorsModule,
    DxcCronEditorModule,
    DxcAccordionModule
  ],
  providers: [
    { provide: MAT_FORM_FIELD_DEFAULT_OPTIONS, useValue: { appearance: 'legacy' } },
    LoaderService,
    RenderEngineService,
    TaskManagerHelperService
  ]
})
export class TaskManagerModule { 
  static forRoot(): ModuleWithProviders<any> {
    return {
      ngModule: TaskManagerModule
    };
  }
}
