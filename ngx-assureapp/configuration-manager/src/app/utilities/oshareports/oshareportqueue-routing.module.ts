import { Routes, RouterModule } from '@angular/router';
import { OshaReportComponent } from './oshareportqueue.component';

const routes: Routes = [
  {
    path: '', component: OshaReportComponent, data: { title: 'oshareportparm' }
  }
];

export const OshaReportSetupRoutes = RouterModule.forChild(routes);