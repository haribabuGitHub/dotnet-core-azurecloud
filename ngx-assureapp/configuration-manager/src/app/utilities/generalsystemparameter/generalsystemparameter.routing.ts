import { GeneralsystemparameterComponent } from './generalsystemparameter.component';
import { Routes, RouterModule, ExtraOptions } from '@angular/router';

const routes: Routes = [
  {
    path: '', component: GeneralsystemparameterComponent, data: { title: 'generalsystemparm' },
  }
];

export const GeneralSystemParameterRoutes = RouterModule.forChild(routes);
