import { AppComponent } from './app.component';
import { NgModule } from '@angular/core';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  { path: '', component: AppComponent },
  {

    path: 'utilities', loadChildren: () =>
      import('./utilities/utilities.module').then(m => m.UtilitiesModule)
  }
];
  const routerOptions: ExtraOptions = {
    scrollPositionRestoration: 'enabled',
    anchorScrolling: 'enabled',
    scrollOffset: [0,  64 + 16],
    useHash: true, onSameUrlNavigation: 'reload'
  };

@NgModule({
  imports: [RouterModule.forRoot(routes,routerOptions
    )],
  exports: [RouterModule]
})
export class AppRoutingModule { }
