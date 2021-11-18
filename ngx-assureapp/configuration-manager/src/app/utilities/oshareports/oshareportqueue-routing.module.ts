import { Routes, RouterModule } from '@angular/router';
import { FAQComponent } from './faq/faq.component';
import { OshaReportComponent } from './oshareportqueue.component';

const routes: Routes = [
  {
    path: '', component: OshaReportComponent, data: { title: 'oshareportparm' }
  },
  {
    path: 'faq', component: FAQComponent,
    data: { title: 'faqparm' }
  }
];

export const OshaReportSetupRoutes = RouterModule.forChild(routes);