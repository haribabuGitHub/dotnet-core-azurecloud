import { MenuComponent } from './components/menu/menu.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

const routes: Routes = [

  { path: 'home', component: MenuComponent },
  {
    path: 'utilities', loadChildren: () =>
      import('../utilities/utilities.module').then(m => m.UtilitiesModule)
  }];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
