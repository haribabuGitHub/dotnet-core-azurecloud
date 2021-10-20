import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { LeavePlanComponent } from './leaveplan.component';

const routes: Routes = [
  {
    path: '', component: LeavePlanComponent, data: { title: 'leaveplan' }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class LeavePlanRoutingModule { }
