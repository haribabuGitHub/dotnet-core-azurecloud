import { Routes, RouterModule } from '@angular/router';
import { AutoDiaryComponent } from './autodiary.component';
import { AutoDiaryWizardComponent } from './autodiarywizard/autodiarywizard.component';

const routes: Routes = [
  {
    path: '', component: AutoDiaryComponent, data: { title: 'autodiaryparm' }
  },
  {
    path: 'diary/:diaryId', component: AutoDiaryWizardComponent,
  }
];

export const AutoDiaryRoutes = RouterModule.forChild(routes);
