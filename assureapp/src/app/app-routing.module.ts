// import { MenuComponent } from './components/menu/menu.component';
// import { IframerComponent } from './components/iframer/iframer.component';
// import { ErrorComponent } from './components/error/error.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

const routes: Routes = [
  // {
  //   path: 'logout', component: ErrorComponent
  // },
  // {
  //   path: 'forbidden', component: ErrorComponent
  // },
  // {
  //   path: 'utilities', component: IframerComponent
  // },
  // {
  //   path: 'maintenance', component: IframerComponent
  // },
  // {
  //   path: 'document', component: IframerComponent
  // },
  // {
  //   path: '', component: IframerComponent
  // }
  {
    path: 'utilities', loadChildren: () =>
      import('./core/core.module').then(m => m.CoreModule)
  },
  {
    path: 'menu', loadChildren: () =>
      import('./menuconfiguration/menuconfiguration.module').then(m => m.MenuconfigurationModule)
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, onSameUrlNavigation: 'reload' })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
