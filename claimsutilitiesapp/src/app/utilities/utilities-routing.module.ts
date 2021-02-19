import { FieldsComponent } from './supplementaldata/supplementalfielddata-section/fields/fields.component';
import { IndexesComponent } from './supplementaldata/supplementalfielddata-section/indexes/indexes.component';
import { AdmintablesComponent } from './supplementaldata/supplementalfielddata-section/admintables/admintables.component';

import { SupplementaldataComponent } from './supplementaldata/supplementaldata.component';
import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import {LobparametersetupComponent} from './lobparametersetup/lobparametersetup.component';
import { PaymentparameterComponent } from './paymentparameter/paymentparameter.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { CodeRelationshipComponent } from './coderelationship/coderelationship.component';
import { UtilitiesComponent } from './utilities.component';
import { Global360Component } from './global360/global360.component';
import { RequestForEvidenceComponent } from './global360/template-list/request-for-evidence/request-for-evidence.component';

const routes: Routes = [{
  path: '', component: UtilitiesComponent,
  children: [
    { path: 'systemparameter', component: GeneralsystemparameterComponent, data: { title: 'generalsystemparm' } },
    { path: 'lineofbusiness/gc', component: LobparametersetupComponent, data: { title: 'lobparametergc' }},
    { path: 'lineofbusiness/hc', component: LobparametersetupComponent, data: { title: 'lobparameterhc' }},
    { path: 'lineofbusiness/lc', component: LobparametersetupComponent, data: { title: 'lobparameterlc' }},
    { path: 'lineofbusiness/di', component: LobparametersetupComponent, data: { title: 'lobparameterdi' }},
    { path: 'lineofbusiness/pc', component: LobparametersetupComponent, data: { title: 'lobparameterpc' }},
    { path: 'lineofbusiness/va', component: LobparametersetupComponent, data: { title: 'lobparameterva' }},
    { path: 'lineofbusiness/wc', component: LobparametersetupComponent, data: { title: 'lobparameterwc' }},
    { path: 'paymentparameter', component: PaymentparameterComponent, data: { title: 'paymentsetupparm' }},
    { path: 'coderelationship', component: CodeRelationshipComponent, data: { title: 'coderelationshipparm' }},
    { path: 'supplementaldata', component: SupplementaldataComponent, data: { title: 'supplementaldata', tabletype: '6' }},
    { path: 'supplementaldata/indexes', component: IndexesComponent, data: { title: 'supplementalindex',pagetitle: 'supplementaltables', tabletype: '6' }},
    { path: 'supplementaldata/fields', component: FieldsComponent, data: { title: 'supplementalfield' , pagetitle: 'supplementaltables', tabletype: '6'}},
    { path: 'juristables', component: SupplementaldataComponent, data: { title: 'jurisdictional', tabletype: '9' }},
	 { path: 'juristables/indexes', component: IndexesComponent, data: { title: 'juristablesindex', pagetitle: 'juristables', tabletype: '9' }},
    { path: 'juristables/fields', component: FieldsComponent, data: { title: 'juristablesfield' , pagetitle: 'juristables', tabletype: '9'}},
     { path: 'admintables', component: SupplementaldataComponent, data: { title: 'administrative', tabletype: '8' }},
	 { path: 'admintables/indexes', component: IndexesComponent, data: { title: 'admintablesindex', pagetitle: 'admintables', tabletype: '8' }},
     { path: 'admintables/addtable', component: AdmintablesComponent, data: { title: 'addadmintables', pagetitle: 'admintables', tabletype: '8' }},
    { path: 'admintables/fields', component: FieldsComponent, data: { title: 'admintablesfield' , pagetitle: 'admintables', tabletype: '8'}},
     { path: 'systemadmintables', component: SupplementaldataComponent, data: { title: 'sadministrative', tabletype: '8' }},
	  { path: 'systemadmintables/indexes', component: IndexesComponent, data: { title: 'systemadmintablesindex', pagetitle: 'systemadmintables', tabletype: '8' }},
    { path: 'systemadmintables/fields', component: FieldsComponent, data: { title: 'systemadmintablesfield' , pagetitle: 'systemadmintables', tabletype: '8'}},
     {
      path: 'scripteditor', data: { title: 'paymentsetupparm' },
      loadChildren: () => import('./script-editor/script-editor.module').then(m => m.ScriptEditorModule)
    },
    { path: 'global360', component: Global360Component, data: { title: 'global360parm' }},
    { path: 'global360/requestforevidence' , component: RequestForEvidenceComponent , data: { title: 'requestforevidence' }}
   ]
}];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UtilitiesRoutingModule { }
