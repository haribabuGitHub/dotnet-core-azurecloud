import { Routes, RouterModule, ExtraOptions } from '@angular/router';
import { NccicodeandstaterelationshipComponent } from './nccicodeandstaterelationship.component';

const routes: Routes = [
  {
    path: '', component: NccicodeandstaterelationshipComponent, data: { title: 'nccistaemappingsparm' },
  }
];

export const NcciAndStateRelatioRoutes = RouterModule.forChild(routes);