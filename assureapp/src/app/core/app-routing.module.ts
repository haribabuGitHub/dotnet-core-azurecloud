import { ErrorComponent } from './components/error/error.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';

const routes: Routes = [
  {
    path: 'logout', component: ErrorComponent
  },
  {
    path: 'forbidden', component: ErrorComponent
  },
  {
    path: 'utilities', loadChildren: () =>
      import('../utilities/utilities.module').then(m => m.UtilitiesModule)
  }];

@NgModule({
  imports: [RouterModule.forRoot(routes, { useHash: true, onSameUrlNavigation: 'reload' })],
  exports: [RouterModule]
})
export class AppRoutingModule { }
