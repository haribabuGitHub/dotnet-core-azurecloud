import { Routes, RouterModule } from '@angular/router';
import { ExchangeratesetupComponent } from './exchangeratesetup.component';

const routes: Routes = [
  {
    path: '', component: ExchangeratesetupComponent, data: { title: 'exchangeratesetupparm' }
  }
];

export const ExchangeRateSetupRoutes = RouterModule.forChild(routes);