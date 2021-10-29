import { Routes, RouterModule } from '@angular/router';
import { ReportaccessrightsComponent } from './reportaccessrights.component';

const routes: Routes = [
  {
    path: '', component: ReportaccessrightsComponent, data: { title: 'reportaccessrightsparm' }
  }
];

export const ReportAccessRightsRoutes = RouterModule.forChild(routes);