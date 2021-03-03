import { FieldsComponent } from './supplementaldata/supplementalfielddata-section/fields/fields.component';
import { IndexesComponent } from './supplementaldata/supplementalfielddata-section/indexes/indexes.component';
import { AdmintablesComponent } from './supplementaldata/supplementalfielddata-section/admintables/admintables.component';
import { SupplementaldataComponent } from './supplementaldata/supplementaldata.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { CodeRelationshipComponent } from './coderelationship/coderelationship.component';
import { UtilitiesComponent } from './utilities.component';

const routes: Routes = [{
  path: '', component: UtilitiesComponent,
  children: [
    {
      path: 'systemparameter', data: { title: 'generalsystemparm' },
      loadChildren: () => import('./generalsystemparameter/generalsystemparameter.module').then(m => m.GeneralsystemparameterModule)
    },
    {
      path: 'paymentparameter', data: { title: 'paymentsetupparm' },
      loadChildren: () => import('./paymentparameter/paymentparameter.module').then(m => m.PaymentparameterModule)
    },
    {
      path: 'lineofbusiness', data: { title: 'lobparameter' },
      loadChildren: () => import('./lobparametersetup/lobparametersetup.module').then(m => m.LobparametersetupModule)
    },
    {
      path: 'coderelationship', data: { title: 'coderelationshipparm' },
      loadChildren: () => import('./coderelationship/coderelationship.module').then(m => m.CoderelationshipModule)
    },

    {
      path: 'supplementaldata', data: { title: 'supplementaldata', tabletype: '6' },
      loadChildren: () => import('./supplementaldata/supplemental.module').then(m => m.SupplementalModule)
    },
    {
      path: 'juristables', data: { title: 'supplementaldata', tabletype: '6' },
      loadChildren: () => import('./supplementaldata/juristables.module').then(m => m.JuristablesModule)
    },


    {
      path: 'systemadmintables', component: SupplementaldataComponent,
      data: { title: 'sadministrative', tabletype: '8' }
    },
    {
      path: 'systemadmintables/indexes', component: IndexesComponent,
      data: { title: 'systemadmintablesindex', pagetitle: 'systemadmintables', tabletype: '8' }
    },
    {
      path: 'systemadmintables/fields', component: FieldsComponent,
      data: { title: 'systemadmintablesfield', pagetitle: 'systemadmintables', tabletype: '8' }
    },
    {
      path: 'global360', data: { title: 'global360parm' },
      loadChildren: () => import('./global360/global360.module').then(m => m.Global360Module)
    }
  ]
}];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UtilitiesRoutingModule { }
