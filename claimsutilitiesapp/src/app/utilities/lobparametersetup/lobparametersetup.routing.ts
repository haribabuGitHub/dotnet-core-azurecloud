import { LobparametersetupComponent } from './../lobparametersetup/lobparametersetup.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  { path: 'gc', component: LobparametersetupComponent, data: { title: 'lobparametergc' } },
  { path: 'hc', component: LobparametersetupComponent, data: { title: 'lobparameterhc' } },
  { path: 'lc', component: LobparametersetupComponent, data: { title: 'lobparameterlc' } },
  { path: 'di', component: LobparametersetupComponent, data: { title: 'lobparameterdi' } },
  { path: 'pc', component: LobparametersetupComponent, data: { title: 'lobparameterpc' } },
  { path: 'va', component: LobparametersetupComponent, data: { title: 'lobparameterva' } },
  { path: 'wc', component: LobparametersetupComponent, data: { title: 'lobparameterwc' } }

];

export const LOBParameterRoutes = RouterModule.forChild(routes);
