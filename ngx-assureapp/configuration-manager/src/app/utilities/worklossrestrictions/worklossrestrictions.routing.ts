import { Routes, RouterModule } from '@angular/router';
import { WorklossrestrictionsComponent } from './worklossrestrictions.component';

const routes: Routes = [
  {
    path: '', component: WorklossrestrictionsComponent, data: { title: 'worklossrestrictionsparm' }
  }
];

export const WorklossRestrictionsRoutes = RouterModule.forChild(routes);