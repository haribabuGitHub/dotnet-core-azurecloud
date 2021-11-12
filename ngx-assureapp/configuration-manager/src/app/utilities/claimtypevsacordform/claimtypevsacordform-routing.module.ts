import { Routes, RouterModule } from '@angular/router';
import { ClaimtypevsacordformComponent } from './claimtypevsacordform.component';

const routes: Routes = [
  {
    path: '', component: ClaimtypevsacordformComponent, data: { title: 'claimtypevsacordformparm' }
  }
];

export const ClaimtypevsacordformRoutes = RouterModule.forChild(routes);
