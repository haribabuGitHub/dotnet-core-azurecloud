import { Routes, RouterModule } from '@angular/router';
import { FAQComponent } from './faq/faq.component';
import { OshaAvailableReportComponent } from './oshaavailablereport/oshaavailablereport.component';

const routes: Routes = [
  {
    path: '', component: OshaAvailableReportComponent, data: { title: 'oshaavailablereportparm' }
  },
  {
    path: 'faq', component: FAQComponent,
    data: { title: 'faqparm' }
  }
];

export const OshaAvailableReportSetupRoutes = RouterModule.forChild(routes);