import { Routes, RouterModule } from '@angular/router';
import { ClaimtypeChangeoptionComponent } from './claimtype-changeoption.component';

const routes: Routes = [
  {
    path: '', component: ClaimtypeChangeoptionComponent, data: { title: 'claimtypechangeoptionsetup' }
  }
];

export const ClaimtypeChangeoptionRoutes = RouterModule.forChild(routes);
