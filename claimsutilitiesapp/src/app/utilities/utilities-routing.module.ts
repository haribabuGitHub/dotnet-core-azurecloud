import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import {LobparametersetupComponent} from './lobparametersetup/lobparametersetup.component';
import { PaymentparameterComponent } from './paymentparameter/paymentparameter.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

import { UtilitiesComponent } from './utilities.component';

const routes: Routes = [{
  path: '', component: UtilitiesComponent,
  children: [
    { path: 'systemparameter', component: GeneralsystemparameterComponent, data: { title: 'generalsystemparm' } },
    { path: 'lineofbusiness/241', component: LobparametersetupComponent, data: { title: 'lobparametergc' }},
    { path: 'lineofbusiness/847', component: LobparametersetupComponent, data: { title: 'lobparameterhc' }},
    { path: 'lineofbusiness/846', component: LobparametersetupComponent, data: { title: 'lobparameterlc' }},
    { path: 'lineofbusiness/844', component: LobparametersetupComponent, data: { title: 'lobparameterdi' }},
    { path: 'lineofbusiness/845', component: LobparametersetupComponent, data: { title: 'lobparameterpc' }},
    { path: 'lineofbusiness/242', component: LobparametersetupComponent, data: { title: 'lobparameterva' }},
    { path: 'lineofbusiness/243', component: LobparametersetupComponent, data: { title: 'lobparameterwc' }},
    { path: 'paymentparameter', component: PaymentparameterComponent, data: { title: 'paymentsetupparm' }}
   
   ]
}];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UtilitiesRoutingModule { }
