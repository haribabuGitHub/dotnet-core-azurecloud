import { Routes, RouterModule } from '@angular/router';
import { IaiabcfundsComponent } from './iaiabcfunds.component';

const routes: Routes = [
  {
    path: '', component: IaiabcfundsComponent, data: { title: 'iaiabcfundsparm' }
  }
];

export const IaiabcfundsRoutes = RouterModule.forChild(routes);