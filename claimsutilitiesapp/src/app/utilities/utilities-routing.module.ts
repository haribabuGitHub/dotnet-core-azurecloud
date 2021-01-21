import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import {LobparametersetupComponent} from './lobparametersetup/lobparametersetup.component';
import { PaymentparameterComponent } from './paymentparameter/paymentparameter.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { CodeRelationshipComponent } from './coderelationship/coderelationship.component';
import { UtilitiesComponent } from './utilities.component';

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
    { path: 'coderelationship', component: CodeRelationshipComponent, data: { title: 'coderelationshipparm' }}
   ]
}];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UtilitiesRoutingModule { }
