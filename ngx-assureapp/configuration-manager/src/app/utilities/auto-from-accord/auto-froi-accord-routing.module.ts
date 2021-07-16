import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { AutoFroiAccordSetupComponent } from './auto-froi-accord-setup/auto-froi-accord-setup.component';


const routes: Routes = [

  { path: '', component: AutoFroiAccordSetupComponent, data: { title: 'autofroiaccordsetupparm' } },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AutoFroiAccordRoutingModule { }
