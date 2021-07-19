import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { MaintenancemodeComponent } from './maintenancemode.component';

const routes: Routes = [
  {
    path: '', component: MaintenancemodeComponent, data: { title: 'maintenancemode' }
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class MaintenancemodeRoutingModule { }
