import { MenuConfigurationComponent } from './menu-configuration/menu-configuration.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

const routes: Routes = [
  {
    path: '', component: MenuConfigurationComponent
  }
  // {
  //   path: 'utilities', loadChildren: () =>
  //     import('../utilities/utilities.module').then(m => m.UtilitiesModule)
  // },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
