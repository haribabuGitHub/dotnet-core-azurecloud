import { OccurenceparameterComponent} from './../occurenceparameter/occurenceparameter.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  { path: '', component: OccurenceparameterComponent, data: { title: 'occurencesetupparm' } },
];

export const OccurenceParameterRoutes = RouterModule.forChild(routes);
