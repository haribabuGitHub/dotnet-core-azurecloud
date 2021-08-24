import { Routes, RouterModule, ExtraOptions } from '@angular/router';
import { ClientinformationsetupComponent } from './clientinformationsetup.component';

const routes: Routes = [
  {
    path: '', component: ClientinformationsetupComponent, data: { title: 'clientinformation' },
  },
];

export const ClientInformationSetupRoutes = RouterModule.forChild(routes);
