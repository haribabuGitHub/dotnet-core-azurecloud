import { ExampleComponent } from './example/example.component';
import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { UtilityMenuComponent } from './menu/menu.component';

import { UtilitiesComponent } from './utilities.component';

const routes: Routes = [{
  path: '', component: UtilitiesComponent,
  children: [
    { path: '', component: UtilityMenuComponent, data: { title: 'utilities' } },
    { path: 'systemparameter', component: GeneralsystemparameterComponent, data: { title: 'generalsystemparm' } },
    { path: 'demo', component: ExampleComponent }]
}];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class UtilitiesRoutingModule { }
