import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

import { UtilitiesComponent } from './utilities.component';

const routes: Routes = [{
  path: '', component: UtilitiesComponent,
  children: [{ path: 'systemparameter', component: GeneralsystemparameterComponent }]
}];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UtilitiesRoutingModule { }
