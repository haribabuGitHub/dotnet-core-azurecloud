import { MainComponent } from './components/main/main.component';
import { IframerComponent } from './components/iframer/iframer.component';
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
    path: 'utilities', component: IframerComponent
  },
  {
    path: 'maintenance', component: IframerComponent
  },
  {
    path: 'document', component: IframerComponent
  },
  {
    path: '', component: MainComponent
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
