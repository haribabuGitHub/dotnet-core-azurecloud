import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { AutoassignadjustercustomizationComponent } from './autoassignadjustercustomization.component';

const routes: Routes = [
  {
    path: '', component: AutoassignadjustercustomizationComponent, data: { title: 'autoassignadjustercustomization' }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AutoassignadjustercustomizationRoutingModule { }
