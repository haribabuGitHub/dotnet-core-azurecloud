import { Routes, RouterModule } from '@angular/router';
import { FlmaxrateComponent } from './flmaxrate.component';

const routes: Routes = [
  {
    path: '', component: FlmaxrateComponent, data: { title: 'flmaxrateparm' }
  }
];

export const FLMaxRateSetupRoutes = RouterModule.forChild(routes);