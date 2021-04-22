import { Routes, RouterModule, ExtraOptions } from '@angular/router';
import { LocalizationComponent } from './localization.component';

const routes: Routes = [
  {
    path: '', component: LocalizationComponent,data: { title: 'localization' },
  },
];

export const LocalizationSetupRoutes = RouterModule.forChild(routes);
