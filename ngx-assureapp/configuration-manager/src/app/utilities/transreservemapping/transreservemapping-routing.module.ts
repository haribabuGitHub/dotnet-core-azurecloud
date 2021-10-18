import { Routes, RouterModule } from '@angular/router';
import { TransreservemappingComponent } from './transreservemapping.component';

const routes: Routes = [
  {
    path: '', component: TransreservemappingComponent, data: { title: 'transreservemappingparm' }
  }
];

export const TransreservemappingRoutes = RouterModule.forChild(routes);
