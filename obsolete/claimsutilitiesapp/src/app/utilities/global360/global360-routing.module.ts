import { Routes, RouterModule } from '@angular/router';
import { Global360Component } from './global360.component';
import { Global360TemplateMappingStepsComponent } from './template-list/global360-template-mapping-steps/global360-template-mapping-steps.component';
import { RequestForEvidenceComponent } from './template-list/request-for-evidence/request-for-evidence.component';


const routes: Routes = [
  {
    path: '', component: Global360Component, data: { title: 'global360parm' },
  },
  {
    path: 'requestforevidence', component: RequestForEvidenceComponent
  },
  {
    path: 'mappingTemplateSteps', component: Global360TemplateMappingStepsComponent
  }
];


export const Global360Routes = RouterModule.forChild(routes);
