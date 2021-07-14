import { Routes, RouterModule } from '@angular/router';
import { QueryDesignerComponent } from './querydesigner.component';
import { QueryDesignerWizardComponent } from './querydesignerwizard/querydesignerwizard.component';

const routes: Routes = [
  {
    path: '', component: QueryDesignerComponent, data: { title: 'querydesignerparm' }
  },
  {
    path: 'search/:searchId', component: QueryDesignerWizardComponent,
  }
];

export const QueryDesignerRoutes = RouterModule.forChild(routes);
